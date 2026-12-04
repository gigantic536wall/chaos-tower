using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Assemblies;

namespace ChaosTower.Tests.EditMode
{
    // Guards the one-way dependency graph between our assemblies (Docs/ARCHITECTURE.md).
    public sealed class AssemblyBoundaryTests
    {
        private const string OwnPrefix = "ChaosTower.";
        private const string ProjectRoot = "Assets/_Project";

        private static readonly Dictionary<string, string[]> Allowed = new Dictionary<string, string[]>
        {
            ["ChaosTower.Core"] = new string[0],
            ["ChaosTower.Gameplay"] = new[] { "ChaosTower.Core" },
            ["ChaosTower.UI"] = new[] { "ChaosTower.Core", "ChaosTower.Gameplay" },
            ["ChaosTower.Platform"] = new[] { "ChaosTower.Core" },
            ["ChaosTower.App"] = new[] { "ChaosTower.Core", "ChaosTower.Gameplay", "ChaosTower.UI", "ChaosTower.Platform" },
            ["ChaosTower.EditorTools"] = new[] { "ChaosTower.Core", "ChaosTower.Gameplay", "ChaosTower.UI", "ChaosTower.Platform", "ChaosTower.App" },
            ["ChaosTower.Tests.EditMode"] = new[] { "ChaosTower.Core", "ChaosTower.Gameplay", "ChaosTower.UI" },
            ["ChaosTower.Tests.PlayMode"] = new[] { "ChaosTower.Core", "ChaosTower.Gameplay" },
        };

        [Serializable]
        private sealed class AsmdefJson
        {
            public string name;
            public string[] references;
        }

        [Test]
        public void AsmdefReferences_AreAllowed()
        {
            var errors = new List<string>();
            string[] guids = AssetDatabase.FindAssets("t:AssemblyDefinitionAsset", new[] { ProjectRoot });
            Assert.That(guids.Length, Is.GreaterThanOrEqualTo(Allowed.Count), "Не найдены asmdef в " + ProjectRoot);

            foreach (string guid in guids)
            {
                AsmdefJson asmdef = ReadAsmdef(AssetDatabase.GUIDToAssetPath(guid));
                foreach (string reference in asmdef.references ?? new string[0])
                {
                    string referenceName = ResolveReferenceName(reference);
                    CheckReference(asmdef.name, referenceName, errors);
                }
            }

            Assert.That(errors, Is.Empty, string.Join("\n", errors));
        }

        [Test]
        public void CompiledReferences_AreAllowed()
        {
            var errors = new List<string>();
            var ownAssemblies = CurrentAssemblies.GetLoadedAssemblies()
                .Where(a => a.GetName().Name.StartsWith(OwnPrefix, StringComparison.Ordinal))
                .ToList();
            Assert.That(ownAssemblies, Is.Not.Empty, "Не загружена ни одна сборка " + OwnPrefix + "*");

            foreach (var assembly in ownAssemblies)
            {
                string name = assembly.GetName().Name;
                foreach (var reference in assembly.GetReferencedAssemblies())
                    CheckReference(name, reference.Name, errors);
            }

            Assert.That(errors, Is.Empty, string.Join("\n", errors));
        }

        private static void CheckReference(string from, string to, List<string> errors)
        {
            if (to == null || !to.StartsWith(OwnPrefix, StringComparison.Ordinal))
                return;

            if (!Allowed.TryGetValue(from, out string[] allowedTargets))
            {
                errors.Add($"{from} отсутствует в таблице разрешённых ссылок AssemblyBoundaryTests.");
                return;
            }

            if (Array.IndexOf(allowedTargets, to) < 0)
            {
                string allowedList = allowedTargets.Length == 0 ? "(ничего)" : string.Join(", ", allowedTargets);
                errors.Add($"{from} не может ссылаться на {to}. Разрешено: {allowedList}");
            }
        }

        private static AsmdefJson ReadAsmdef(string assetPath)
        {
            var asset = AssetDatabase.LoadAssetAtPath<AssemblyDefinitionAsset>(assetPath);
            Assert.That(asset, Is.Not.Null, "Не удалось загрузить " + assetPath);
            return JsonUtility.FromJson<AsmdefJson>(asset.text);
        }

        // asmdef references are either assembly names or "GUID:<guid>" of another asmdef.
        private static string ResolveReferenceName(string reference)
        {
            const string guidPrefix = "GUID:";
            if (!reference.StartsWith(guidPrefix, StringComparison.Ordinal))
                return reference;

            string path = AssetDatabase.GUIDToAssetPath(reference.Substring(guidPrefix.Length));
            return string.IsNullOrEmpty(path) ? reference : ReadAsmdef(path).name;
        }
    }
}
