using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SlotGame.EditorTools
{
    /// <summary>The "Slot Game" menu at the top of the Unity window.</summary>
    internal static class SlotGameMenu
    {
        [MenuItem("Slot Game/1. Build Scene")]
        private static void BuildScene()
        {
            // Asks to save if the open scene has changes. Returns false if the user presses Cancel.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            AssetFactory.CreateFolders();
            AssetFactory.ImportSprites();
            SceneBuilder.Build(AssetFactory.CreateConfig(), AssetFactory.CreateSymbolAnimator());

            PlayerSettings.productName = "Jackpot Slot Game";
            PlayerSettings.defaultWebScreenWidth = 1280;
            PlayerSettings.defaultWebScreenHeight = 720;
            AssetDatabase.SaveAssets();

            Debug.Log("Slot Game: the scene is ready. Press Play!");
        }

        [MenuItem("Slot Game/2. Build WebGL")]
        private static void BuildWebGL()
        {
            // Small files that work on every web server, including GitHub Pages.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ProjectPaths.GameScene },
                locationPathName = ProjectPaths.WebGLBuild,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL
            });

            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("Slot Game: the WebGL build is ready in the folder " + ProjectPaths.WebGLBuild);
            }
            else
            {
                Debug.LogError("Slot Game: the WebGL build failed. Read the red messages above.");
            }
        }
    }
}
