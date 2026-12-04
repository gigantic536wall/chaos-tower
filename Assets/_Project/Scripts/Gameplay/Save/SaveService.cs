using System;
using ChaosTower.Core.Interfaces;
using ChaosTower.Core.Logging;
using UnityEngine;

namespace ChaosTower.Gameplay.Save
{
    // Loads and writes GameProgress (Docs/ARCHITECTURE.md → «Сохранения») and owns its metadata (saveCounter,
    // savedAtUnixMs).
    // Load: local main → backup if damaged; cloud (the caller expires the wait after 5 s); both copies are migrated
    // and merged by SaveMerger (a guest's local progress joins the account's cloud one), then sanitized; nothing →
    // null (new game). A merge of two copies is written back soon. A save from a newer game version is loaded as far
    // as possible, but this session does not write it to the cloud.
    // Write: important events at once (cloud at most once per 15 s), small changes as a dirty flag (local at most
    // once per LocalInterval, cloud every 30 s), Flush on a hidden tab or before an ad. JSON is built only on a
    // write: coins change a few times per move, not per frame.
    public sealed class SaveService : ITickable
    {
        public const float LocalInterval = 1f;
        public const float CloudThrottle = 15f;
        public const float CloudInterval = 30f;

        private readonly ISaveStorage _main;
        private readonly ISaveStorage _backup;
        private readonly ISaveStorage _cloud;
        private readonly SaveMigrator _migrator;
        private readonly SaveSanitizer _sanitizer;
        private readonly Func<long> _nowMs;

        private Action<GameProgress> _onLoaded;
        private GameProgress _local;
        private bool _waitingCloud;
        private bool _merged;
        private GameProgress _progress;
        private string _lastEnvelope;
        private bool _cloudBlocked;
        private bool _suspended;
        private bool _localDirty;
        private bool _cloudDirty;
        private bool _cloudPending;
        private float _sinceLocal = LocalInterval;
        private float _sinceCloud = CloudThrottle;

        public SaveService(ISaveStorage main, ISaveStorage backup, ISaveStorage cloud, SaveMigrator migrator,
            SaveSanitizer sanitizer, Func<long> nowMs)
        {
            _main = main;
            _backup = backup;
            _cloud = cloud;
            _migrator = migrator;
            _sanitizer = sanitizer;
            _nowMs = nowMs;
        }

        public bool IsWaitingForCloud => _waitingCloud;
        public bool CloudWritesBlocked => _cloudBlocked;

        // Calls back exactly once: the merged progress, or null for a new game.
        public void Load(Action<GameProgress> onLoaded)
        {
            _onLoaded = onLoaded;
            _main.Load(OnMainLoaded);
        }

        // The cloud did not answer in time: decide with the local copy; a late answer is ignored.
        public void ExpireCloudWait()
        {
            if (!_waitingCloud)
                return;
            GameLog.Warning("Сохранение: облако не ответило вовремя, загружена локальная копия.");
            Finish(null);
        }

        // The live progress to write from now on. A merge of two copies goes back to both places.
        public void Attach(GameProgress progress)
        {
            _progress = progress;
            if (_merged)
                SaveImportant();
        }

        // Run end, settings, tutorial, a purchase.
        public void SaveImportant()
        {
            if (_progress == null || _suspended)
                return;
            WriteLocal();
            if (_sinceCloud >= CloudThrottle)
                WriteCloud(false);
            else
                _cloudPending = true;
        }

        // Coins, a new record during the run.
        public void MarkDirty()
        {
            _localDirty = true;
            _cloudDirty = true;
        }

        // Hidden tab or before an ad: everything now.
        public void Flush()
        {
            if (_progress == null || _suspended)
                return;
            WriteLocal();
            WriteCloud(true);
        }

        // Account change or a debug reset: no more writes in this session.
        public void Suspend() => _suspended = true;

        public void Tick(float deltaTime)
        {
            _sinceLocal += deltaTime;
            _sinceCloud += deltaTime;
            if (_progress == null || _suspended)
                return;
            if (_localDirty && _sinceLocal >= LocalInterval)
                WriteLocal();
            if ((_cloudPending && _sinceCloud >= CloudThrottle) || (_cloudDirty && _sinceCloud >= CloudInterval))
                WriteCloud(false);
        }

        private void OnMainLoaded(string raw)
        {
            _local = Parse(raw, "основная копия");
            if (_local != null)
                RequestCloud();
            else
                _backup.Load(OnBackupLoaded);
        }

        private void OnBackupLoaded(string raw)
        {
            _local = Parse(raw, "резервная копия");
            RequestCloud();
        }

        private void RequestCloud()
        {
            _waitingCloud = true;
            _cloud.Load(OnCloudLoaded);
        }

        private void OnCloudLoaded(string raw)
        {
            if (_waitingCloud)
                Finish(Parse(raw, "облако"));
        }

        private void Finish(GameProgress cloud)
        {
            _waitingCloud = false;
            Prepare(_local);
            Prepare(cloud);
            _merged = _local != null && cloud != null;
            GameProgress result = SaveMerger.Merge(_local, cloud);
            if (result != null)
                _sanitizer.Sanitize(result);
            _local = null;
            Action<GameProgress> onLoaded = _onLoaded;
            _onLoaded = null;
            onLoaded?.Invoke(result);
        }

        private void Prepare(GameProgress progress)
        {
            if (progress == null)
                return;
            if (progress.version > GameProgress.CurrentVersion)
            {
                _cloudBlocked = true;
                GameLog.Warning($"Сохранение версии {progress.version} новее игры: в облако в эту сессию не пишем.");
            }
            _migrator.Migrate(progress);
        }

        private static GameProgress Parse(string raw, string source)
        {
            if (raw == null)
                return null;
            if (!SaveEnvelope.TryUnwrap(raw, out string payload))
            {
                GameLog.Warning($"Сохранение: {source} повреждена или не читается.");
                return null;
            }
            try
            {
                return JsonUtility.FromJson<GameProgress>(payload);
            }
            catch (Exception)
            {
                GameLog.Warning($"Сохранение: {source} — неверный JSON.");
                return null;
            }
        }

        private void WriteLocal()
        {
            _progress.saveCounter++;
            _progress.savedAtUnixMs = _nowMs();
            _lastEnvelope = SaveEnvelope.Wrap(JsonUtility.ToJson(_progress));
            _main.Save(_lastEnvelope, false, null);
            _backup.Save(_lastEnvelope, false, null);
            _localDirty = false;
            _sinceLocal = 0f;
        }

        private void WriteCloud(bool flush)
        {
            _cloudPending = false;
            _cloudDirty = false;
            _sinceCloud = 0f;
            if (_cloudBlocked)
                return;
            if (_localDirty || _lastEnvelope == null)
                WriteLocal();
            _cloud.Save(_lastEnvelope, flush, null);
        }
    }
}
