using System;
using ChaosTower.Core.Interfaces;
using ChaosTower.Core.Logging;
using ChaosTower.Core.Platform;
using ChaosTower.Gameplay.Data;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace ChaosTower.Gameplay.Quality
{
    // Picks the quality level by device at start (PC: render scale 1; phones and tablets: Mobile, render scale 0.85,
    // D15) and steps down when FpsWatchdog reports a slow stretch: PC → Mobile, then render scale 0.75. Ticks only
    // while the game runs, so a paused tab or an ad never counts. Dispose restores the level and the render scale
    // (in the editor they are project assets).
    public sealed class QualityService : ITickable, IDisposable
    {
        private readonly QualityConfig _config;
        private readonly FpsWatchdog _watchdog;
        private readonly int _originalLevel;
        private UniversalRenderPipelineAsset _scaledAsset;
        private float _originalScale;

        public QualityService(QualityConfig config, PlatformDevice device)
        {
            _config = config;
            _watchdog = new FpsWatchdog(config);
            _originalLevel = QualitySettings.GetQualityLevel();
            SetLevel(device == PlatformDevice.Desktop ? config.desktopLevel : config.mobileLevel);
        }

        public string LevelName => QualitySettings.names[QualitySettings.GetQualityLevel()];

        public void Tick(float deltaTime)
        {
            // Not in the editor: its frame rate says nothing about a phone (an unfocused Editor barely renders), and the
            // quality level and render scale there are project assets — a step down would end up in the next build.
            if (_watchdog.AddFrame(Time.unscaledDeltaTime) && !Application.isEditor)
                StepDown();
        }

        public void Dispose()
        {
            if (_scaledAsset != null)
                _scaledAsset.renderScale = _originalScale;
            _scaledAsset = null;
            if (QualitySettings.GetQualityLevel() != _originalLevel)
                QualitySettings.SetQualityLevel(_originalLevel, true);
        }

        private void StepDown()
        {
            if (LevelName != _config.mobileLevel)
            {
                SetLevel(_config.mobileLevel);
                return;
            }
            var asset = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
            if (asset == null || _scaledAsset != null || asset.renderScale <= _config.reducedRenderScale)
                return;
            _scaledAsset = asset;
            _originalScale = asset.renderScale;
            asset.renderScale = _config.reducedRenderScale;
            GameLog.Info($"Низкий FPS: render scale {_config.reducedRenderScale}.");
        }

        private void SetLevel(string levelName)
        {
            int index = Array.IndexOf(QualitySettings.names, levelName);
            if (index < 0)
            {
                GameLog.Warning($"QualityService: нет уровня качества «{levelName}».");
                return;
            }
            if (index != QualitySettings.GetQualityLevel())
                QualitySettings.SetQualityLevel(index, true);
            GameLog.Info($"Качество: {levelName}.");
        }
    }
}
