using System.Collections.Generic;
using ChaosTower.Core.Logging;

namespace ChaosTower.Gameplay.Save
{
    // Applies migrations one by one (v1 → v2 → v3 …) up to the target version. Version 1 needs none yet.
    public sealed class SaveMigrator
    {
        private readonly IReadOnlyList<ISaveMigration> _migrations;

        public SaveMigrator(IReadOnlyList<ISaveMigration> migrations)
        {
            _migrations = migrations;
        }

        // False when a step is missing; the progress then stays at the last reached version.
        public bool Migrate(GameProgress progress, int targetVersion = GameProgress.CurrentVersion)
        {
            while (progress.version < targetVersion)
            {
                ISaveMigration step = Find(progress.version);
                if (step == null)
                {
                    GameLog.Warning($"Сохранение: нет миграции с версии {progress.version}.");
                    return false;
                }
                step.Apply(progress);
                progress.version = step.FromVersion + 1;
            }
            return true;
        }

        private ISaveMigration Find(int fromVersion)
        {
            for (int i = 0; i < _migrations.Count; i++)
                if (_migrations[i].FromVersion == fromVersion)
                    return _migrations[i];
            return null;
        }
    }
}
