using System.Collections.Generic;
using ChaosTower.Core.Logging;

namespace ChaosTower.Gameplay.Save
{
    // Makes a loaded save safe: no negative numbers, the start skin always owned, the selected skin one of the owned,
    // no duplicates or empty ids, missing objects restored; unknown skin ids dropped once the skin list exists (Ф8).
    // Every fix is logged. Runs once at load (allocations are fine).
    public sealed class SaveSanitizer
    {
        private readonly HashSet<string> _knownSkins;

        // knownSkins == null: skins are not defined yet, any id is kept.
        public SaveSanitizer(IEnumerable<string> knownSkins = null)
        {
            if (knownSkins != null)
                _knownSkins = new HashSet<string>(knownSkins);
        }

        // Returns the number of fixes.
        public int Sanitize(GameProgress progress)
        {
            int fixes = 0;
            if (progress.coins < 0) { progress.coins = 0; fixes += Log("монеты < 0"); }
            if (progress.totalCoinsEarned < 0) { progress.totalCoinsEarned = 0; fixes += Log("totalCoinsEarned < 0"); }
            if (progress.bestHeightCm < 0) { progress.bestHeightCm = 0; fixes += Log("рекорд < 0"); }
            if (progress.bestHeightCmSubmitted > progress.bestHeightCm)
            {
                progress.bestHeightCmSubmitted = progress.bestHeightCm;
                fixes += Log("отправленный рекорд больше рекорда");
            }
            if (progress.stats == null) { progress.stats = new ProgressStats(); fixes += Log("нет stats"); }
            if (progress.settings == null) { progress.settings = new SettingsData(); fixes += Log("нет settings"); }
            fixes += SanitizeSkins(progress);
            return fixes;
        }

        private int SanitizeSkins(GameProgress progress)
        {
            int fixes = 0;
            var owned = new List<string>();
            if (progress.ownedSkins != null)
                foreach (string skin in progress.ownedSkins)
                {
                    if (string.IsNullOrEmpty(skin) || owned.Contains(skin) || (_knownSkins != null && !_knownSkins.Contains(skin)))
                    {
                        fixes += Log($"скин «{skin}» удалён");
                        continue;
                    }
                    owned.Add(skin);
                }
            if (!owned.Contains(GameProgress.StartSkin))
            {
                owned.Insert(0, GameProgress.StartSkin);
                fixes += Log("нет стартового скина");
            }
            progress.ownedSkins = owned;

            if (!owned.Contains(progress.selectedSkin))
            {
                progress.selectedSkin = GameProgress.StartSkin;
                fixes += Log("выбран не купленный скин");
            }

            var views = new List<SkinAdProgress>();
            if (progress.skinAdViews != null)
                foreach (SkinAdProgress entry in progress.skinAdViews)
                {
                    if (entry == null || string.IsNullOrEmpty(entry.skinId) || views.Exists(v => v.skinId == entry.skinId))
                    {
                        fixes += Log("лишняя запись просмотров");
                        continue;
                    }
                    if (entry.views < 0)
                        entry.views = 0;
                    views.Add(entry);
                }
            progress.skinAdViews = views;
            return fixes;
        }

        private static int Log(string what)
        {
            GameLog.Warning("Сохранение исправлено: " + what + ".");
            return 1;
        }
    }
}
