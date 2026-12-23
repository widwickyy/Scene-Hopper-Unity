using System.Collections.Generic;
using NUnit.Framework;

namespace SceneSwitcher.Editor.Tests
{
    public class SceneNamesGeneratorTests
    {
        private List<string> _warnings;
        
        [SetUp]
        public void SetUp() => _warnings = new List<string>();
        
        private string Generate(string existing, params (string guid, string path)[] scenes) =>
            SceneNamesGenerator.Generate(scenes, existing, _warnings);
        
        private static string Scene(string name, string path, string guid) =>
            $"public const string {name} = \"{path}\"; // guid:{guid}\n";
        
        private static string Alias(string name, string target, string guid) =>
            $"[System.Obsolete(\"Scene renamed. Use SceneNames.{target}.\")] public const string {name} = {target}; // guid:{guid}\n";
        
        [TestCase("MainMenu", "MainMenu")]
        [TestCase("Level 1", "Level_1")]
        [TestCase("1-1", "_1_1")]
        [TestCase("new", "_new")]
        [TestCase("SceneNames", "_SceneNames")]
        public void NameBecomesValidIdentifier(string sceneName, string expected)
        {
            var path = $"Assets/{sceneName}.unity";
            StringAssert.Contains(Scene(expected, path, "a"), Generate("", ("a", path)));
        }
        
        [Test]
        public void SameNameGetsFolderPrefix()
        {
            var source = Generate("", ("a", "Assets/World1/Main.unity"), ("b", "Assets/World2/Main.unity"));
            StringAssert.Contains(Scene("World1_Main", "Assets/World1/Main.unity", "a"), source);
            StringAssert.Contains(Scene("World2_Main", "Assets/World2/Main.unity", "b"), source);
        }
        
        [Test]
        public void SameNameAndFolderKeepNumbersWhenReordered()
        {
            var first = ("a", "Assets/X/World/Main.unity");
            var second = ("b", "Assets/Y/World/Main.unity");
            var source = Generate("", first, second);
            StringAssert.Contains(Scene("World_Main", first.Item2, "a"), source);
            StringAssert.Contains(Scene("World_Main_2", second.Item2, "b"), source);
            Assert.AreEqual(source, Generate(source, second, first));
            
            // A new scene that sorts first must not take over a name in use
            var added = Generate(source, ("c", "Assets/A/World/Main.unity"), second, first);
            StringAssert.Contains(Scene("World_Main", first.Item2, "a"), added);
            StringAssert.Contains(Scene("World_Main_2", second.Item2, "b"), added);
            StringAssert.Contains(Scene("World_Main_3", "Assets/A/World/Main.unity", "c"), added);
            Assert.IsEmpty(_warnings);
        }
        
        [Test]
        public void RenameKeepsOldNamesAsAliases()
        {
            var source = Generate("", ("a", "Assets/MainMenu.unity"));
            source = Generate(source, ("a", "Assets/Lobby.unity"));
            StringAssert.Contains(Scene("Lobby", "Assets/Lobby.unity", "a"), source);
            StringAssert.Contains(Alias("MainMenu", "Lobby", "a"), source);
            
            source = Generate(source, ("a", "Assets/Hub.unity"));
            StringAssert.Contains(Alias("MainMenu", "Hub", "a"), source);
            StringAssert.Contains(Alias("Lobby", "Hub", "a"), source);
            Assert.AreEqual(source, Generate(source, ("a", "Assets/Hub.unity")));
            
            source = Generate(source, ("a", "Assets/MainMenu.unity"));
            StringAssert.Contains(Scene("MainMenu", "Assets/MainMenu.unity", "a"), source);
            StringAssert.DoesNotContain("string MainMenu = Hub", source);
            Assert.IsEmpty(_warnings);
        }
        
        [Test]
        public void MoveToOtherFolderCreatesNoAlias()
        {
            var source = Generate(Generate("", ("a", "Assets/Main.unity")), ("a", "Assets/Menus/Main.unity"));
            StringAssert.Contains(Scene("Main", "Assets/Menus/Main.unity", "a"), source);
            StringAssert.DoesNotContain("Obsolete(", source);
        }
        
        [Test]
        public void OtherSceneTakesOldNameWithWarning()
        {
            var source = Generate("", ("a", "Assets/MainMenu.unity"));
            source = Generate(source, ("a", "Assets/Lobby.unity"));
            source = Generate(source, ("a", "Assets/Lobby.unity"), ("b", "Assets/MainMenu.unity"));
            StringAssert.Contains(Scene("MainMenu", "Assets/MainMenu.unity", "b"), source);
            StringAssert.DoesNotContain("Obsolete(", source);
            Assert.AreEqual(1, _warnings.Count);
        }
        
        [Test]
        public void RemovedSceneLosesNameAndAliases()
        {
            var source = Generate("", ("a", "Assets/MainMenu.unity"), ("b", "Assets/Game.unity"));
            source = Generate(source, ("a", "Assets/Lobby.unity"), ("b", "Assets/Game.unity"));
            Assert.AreEqual(Generate("", ("b", "Assets/Game.unity")), Generate(source, ("b", "Assets/Game.unity")));
        }
        
        [Test]
        public void DeletedAliasLineStaysDeleted()
        {
            var source = Generate(Generate("", ("a", "Assets/MainMenu.unity")), ("a", "Assets/Lobby.unity"));
            var cleaned = source.Replace("        " + Alias("MainMenu", "Lobby", "a"), "");
            Assert.AreNotEqual(source, cleaned);
            Assert.AreEqual(cleaned, Generate(cleaned, ("a", "Assets/Lobby.unity")));
        }
    }
}
