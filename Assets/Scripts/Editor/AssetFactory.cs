using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SlotGame.EditorTools
{
    /// <summary>Imports the pictures and creates the data, animation and config files.</summary>
    internal static class AssetFactory
    {
        public static void CreateFolders()
        {
            string[] folders =
            {
                ProjectPaths.Data, ProjectPaths.Animations, ProjectPaths.Prefabs, ProjectPaths.Scenes
            };

            foreach (string folder in folders)
            {
                Directory.CreateDirectory(folder);
            }

            AssetDatabase.Refresh();
        }

        public static void ImportSprites()
        {
            foreach (string file in Directory.GetFiles(ProjectPaths.UI, "*.png"))
            {
                string path = file.Replace('\\', '/');
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;

                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteBorder = GetBorder(Path.GetFileNameWithoutExtension(path));
                importer.SetTextureSettings(settings);

                importer.SaveAndReimport();
            }
        }

        /// <summary>The border is the part of a panel that must not stretch when the panel changes size.</summary>
        private static Vector4 GetBorder(string spriteName)
        {
            switch (spriteName)
            {
                case "Panel": return Vector4.one * 70f;
                case "Box": return Vector4.one * 24f;
                default: return Vector4.zero;
            }
        }

        public static GameConfig CreateConfig()
        {
            // Name, weight (how often it appears), payout (bet x number), is it a Wild?
            // These numbers give about 93% return to player. See the README for the calculation.
            var symbols = new Object[]
            {
                CreateSymbol("Wild", 8, 100, true),
                CreateSymbol("Seven", 10, 25, false),
                CreateSymbol("Bar", 20, 10, false),
                CreateSymbol("Bell", 27, 5, false),
                CreateSymbol("Cherry", 35, 3, false)
            };

            GameConfig config = EditorHelpers.LoadOrCreate<GameConfig>(ProjectPaths.Data + "GameConfig.asset");
            EditorHelpers.SetReferences(config, "symbols", symbols);
            return config;
        }

        private static SymbolData CreateSymbol(string name, int weight, int payout, bool isWild)
        {
            SymbolData symbol = EditorHelpers.LoadOrCreate<SymbolData>(ProjectPaths.Data + name + ".asset");

            var serialized = new SerializedObject(symbol);
            EditorHelpers.FindField(serialized, "displayName").stringValue = name.ToUpperInvariant();
            EditorHelpers.FindField(serialized, "sprite").objectReferenceValue = EditorHelpers.LoadSprite("Symbol" + name);
            EditorHelpers.FindField(serialized, "weight").intValue = weight;
            EditorHelpers.FindField(serialized, "payoutMultiplier").intValue = payout;
            EditorHelpers.FindField(serialized, "isWild").boolValue = isWild;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return symbol;
        }

        /// <summary>Two states: Idle (normal size) and Win (the symbol grows and shrinks again and again).</summary>
        public static AnimatorController CreateSymbolAnimator()
        {
            const string parameter = "IsWinning";
            const string controllerPath = ProjectPaths.Animations + "Symbol.controller";

            AnimationClip idleClip = CreateScaleClip("SymbolIdle", AnimationCurve.Constant(0f, 0.5f, 1f));
            AnimationClip winClip = CreateScaleClip("SymbolWin", new AnimationCurve(
                new Keyframe(0f, 1f, 0f, 0f), new Keyframe(0.25f, 1.12f, 0f, 0f), new Keyframe(0.5f, 1f, 0f, 0f)));

            AssetDatabase.DeleteAsset(controllerPath);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.AddParameter(parameter, AnimatorControllerParameterType.Bool);

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            AnimatorState idle = stateMachine.AddState("Idle"); // The first state is the default state.
            AnimatorState win = stateMachine.AddState("Win");
            idle.motion = idleClip;
            win.motion = winClip;

            AddTransition(idle, win, AnimatorConditionMode.If, parameter);
            AddTransition(win, idle, AnimatorConditionMode.IfNot, parameter);
            return controller;
        }

        private static void AddTransition(AnimatorState from, AnimatorState to, AnimatorConditionMode mode, string parameter)
        {
            AnimatorStateTransition transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.duration = 0.05f;
            transition.AddCondition(mode, 0f, parameter);
        }

        private static AnimationClip CreateScaleClip(string name, AnimationCurve curve)
        {
            var clip = new AnimationClip();

            foreach (string axis in new[] { "x", "y", "z" })
            {
                EditorCurveBinding binding = EditorCurveBinding.FloatCurve("", typeof(RectTransform), "m_LocalScale." + axis);
                AnimationUtility.SetEditorCurve(clip, binding, curve);
            }

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            string path = ProjectPaths.Animations + name + ".anim";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }
    }
}
