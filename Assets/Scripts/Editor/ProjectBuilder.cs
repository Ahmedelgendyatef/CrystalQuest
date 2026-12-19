using UnityEditor;
using UnityEngine;

namespace CrystalQuest.Editor
{
    /// <summary>
    /// One-click project builder. Run from the command line with:
    ///   Unity.exe -batchmode -projectPath D:\UnityProjects\CrystalQuest
    ///             -executeMethod CrystalQuest.Editor.ProjectBuilder.BuildAll -quit
    /// or from the editor menu: Crystal Quest > Build Whole Project.
    /// The whole flow is idempotent: re-running rebuilds assets/scenes cleanly.
    /// </summary>
    public static class ProjectBuilder
    {
        [MenuItem("Crystal Quest/Build Whole Project")]
        public static void BuildAll()
        {
            Debug.Log("[CrystalQuest] ===== BUILD START =====");

            // Remove the template's SampleScene so the shipped game only
            // contains our three scenes (keeps the submission tidy).
            if (AssetDatabase.LoadAssetAtPath<Object>("Assets/Scenes/SampleScene.unity") != null)
                AssetDatabase.DeleteAsset("Assets/Scenes/SampleScene.unity");

            AssetFinder.ConfigureImporters();
            AssetFinder.SetupTagsAndLayers();
            AssetFinder.BuildSpriteLookup();

            PrefabFactory.BuildAll();
            SceneFactory.BuildMainMenu();
            SceneFactory.BuildLevel1();
            SceneFactory.BuildLevel2();

            // Scene order in Build Settings: menu first, then the levels.
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/_Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/_Scenes/Level 1.unity", true),
                new EditorBuildSettingsScene("Assets/_Scenes/Level 2.unity", true),
            };

            PlayerSettings.companyName = "Crystal Quest Team";
            PlayerSettings.productName = "Crystal Quest";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = false;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CrystalQuest] ===== BUILD DONE: open Assets/_Scenes/MainMenu and press Play =====");
        }
    }
}
