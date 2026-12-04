using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.WebGL;
using UnityEngine;

namespace ChaosTower.EditorTools
{
    // WebGL builds for Yandex Games: Tools menu or CLI
    // (-executeMethod ChaosTower.EditorTools.BuildScript.BuildRelease).
    // Checks requirement 1.22 (index.html in the archive root, ASCII file names) and logs the compressed size.
    public static class BuildScript
    {
        private const string BuildsRoot = "Builds";
        private const string ArchivePrefix = "ChaosTower";
        private const long CompressedBudgetBytes = 15L * 1024 * 1024;
        private static readonly Regex SafeFileName = new Regex(@"^[A-Za-z0-9._\-/]+$");

        [MenuItem("Tools/Build WebGL/Development")]
        public static void BuildDevelopment() => Build(development: true);

        [MenuItem("Tools/Build WebGL/Release")]
        public static void BuildRelease() => Build(development: false);

        private static void Build(bool development)
        {
            string mode = development ? "Dev" : "Release";
            string outputDir = Path.Combine(BuildsRoot, "WebGL_" + mode);
            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0)
            {
                Fail("В Build Settings нет сцен. Запустите Tools → Apply Project Settings.");
                return;
            }

            if (Directory.Exists(outputDir))
                Directory.Delete(outputDir, true);

            WebGLExceptionSupport previousExceptions = PlayerSettings.WebGL.exceptionSupport;
            WasmCodeOptimization previousOptimization = UserBuildSettings.codeOptimization;
            bool previousBackground = PlayerSettings.runInBackground;
            BuildReport report;
            try
            {
                // The player pauses with a hidden tab; editor tools turn this on for unfocused play tests.
                PlayerSettings.runInBackground = false;
                PlayerSettings.WebGL.exceptionSupport = development
                    ? WebGLExceptionSupport.FullWithStacktrace
                    : WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
                UserBuildSettings.codeOptimization = development
                    ? WasmCodeOptimization.BuildTimes
                    : WasmCodeOptimization.DiskSizeLTO;

                report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = outputDir,
                    target = BuildTarget.WebGL,
                    options = development ? BuildOptions.Development : BuildOptions.None,
                });
            }
            finally
            {
                PlayerSettings.WebGL.exceptionSupport = previousExceptions;
                UserBuildSettings.codeOptimization = previousOptimization;
                PlayerSettings.runInBackground = previousBackground;
            }

            if (report.summary.result != BuildResult.Succeeded)
            {
                Fail($"Сборка {mode} не удалась: {report.summary.result}, ошибок: {report.summary.totalErrors}.");
                return;
            }

            List<string> problems = Validate(outputDir);
            long compressedBytes = Directory.GetFiles(Path.Combine(outputDir, "Build")).Sum(f => new FileInfo(f).Length);
            string sizeText = $"{compressedBytes / (1024f * 1024f):0.00} МБ";
            // Development builds are emitted uncompressed, so the budget applies to Release only.
            if (!development && compressedBytes > CompressedBudgetBytes)
                problems.Add($"Сжатый билд {sizeText} больше бюджета {CompressedBudgetBytes / (1024 * 1024)} МБ.");

            if (problems.Count > 0)
            {
                Fail($"Сборка {mode} не прошла проверки:\n- " + string.Join("\n- ", problems));
                return;
            }

            string zipPath = Path.Combine(BuildsRoot, $"{ArchivePrefix}_{mode}_{DateTime.Now:yyyyMMdd_HHmm}.zip");
            if (File.Exists(zipPath))
                File.Delete(zipPath);
            ZipFile.CreateFromDirectory(outputDir, zipPath, System.IO.Compression.CompressionLevel.Optimal, includeBaseDirectory: false);

            Debug.Log($"[BuildScript] {mode}: OK. Размер Build/: {sizeText}. " +
                      $"Время: {report.summary.totalTime:mm\\:ss}. Архив: {Path.GetFullPath(zipPath)}");
        }

        private static List<string> Validate(string outputDir)
        {
            var problems = new List<string>();
            if (!File.Exists(Path.Combine(outputDir, "index.html")))
                problems.Add("index.html отсутствует в корне билда.");

            string root = Path.GetFullPath(outputDir) + Path.DirectorySeparatorChar;
            foreach (string file in Directory.GetFiles(outputDir, "*", SearchOption.AllDirectories))
            {
                string relative = Path.GetFullPath(file).Substring(root.Length).Replace('\\', '/');
                if (!SafeFileName.IsMatch(relative))
                    problems.Add($"Недопустимое имя файла (пробелы или не ASCII): {relative}");
            }
            return problems;
        }

        private static void Fail(string message)
        {
            Debug.LogError("[BuildScript] " + message);
            if (Application.isBatchMode)
                EditorApplication.Exit(1);
        }
    }
}
