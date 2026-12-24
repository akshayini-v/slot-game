using System;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SlotGame.EditorTools
{
    /// <summary>Creates the prefabs and the game scene, and connects all the scripts.</summary>
    internal static class SceneBuilder
    {
        private const int ReelCount = 3;
        private const int ViewsPerReel = 4;

        // The machine pictures are 816 x 624 pixels. We scale them to fill the 1080 pixel high screen.
        private static readonly Vector2 ScreenSize = new Vector2(1920f, 1080f);
        private static readonly Vector2 MachineSize = new Vector2(816f, 624f);
        private const float MachineScale = 1080f / 624f;
        private const float MachineOffsetX = -74f; // Puts the machine body in the middle (the art is not centered).

        // Positions in the machine picture, measured in pixels from its top left corner.
        private static readonly float[] ReelLeft = { 229f, 359f, 489f };
        private const float ReelTop = 246f;
        private static readonly Vector2 ReelSize = new Vector2(108f, 210f);

        private static readonly Color Gold = new Color(1f, 0.78f, 0.36f);

        public static void Build()
        {
            // The new scene must come first. Opening a scene removes unused assets from memory,
            // so assets that were loaded before it would become empty links in the scene.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameConfig config = AssetFactory.CreateConfig();
            GameObject reelPrefab = CreateReelPrefab(CreateSymbolPrefab(config, AssetFactory.CreateSymbolAnimator()));

            CreateCamera();
            CreateEventSystem();

            Transform canvas = CreateCanvas();
            UIFactory.Stretch(UIFactory.CreateImage("Background", canvas, "Background", Vector2.zero, Vector2.zero).rectTransform);

            RectTransform machine = UIFactory.CreateRect("Machine", canvas, new Vector2(MachineOffsetX, 0f), MachineSize);
            machine.localScale = new Vector3(MachineScale, MachineScale, 1f);

            Object[] reels = CreateReels(machine, reelPrefab);
            LeverController lever = CreateLever(machine);
            CreatePaytable(canvas, config);
            SlotUI ui = CreateGameUI(canvas);
            SoundManager sound = CreateSoundManager();
            ConfirmPopup popup = CreatePopup(canvas); // Created last, so it is drawn on top.

            var slotMachine = new GameObject("SlotMachine").AddComponent<SlotMachine>();
            EditorHelpers.SetReference(slotMachine, "config", config);
            EditorHelpers.SetReferences(slotMachine, "reels", reels);
            EditorHelpers.SetReference(slotMachine, "lever", lever);
            EditorHelpers.SetReference(slotMachine, "ui", ui);
            EditorHelpers.SetReference(slotMachine, "popup", popup);
            EditorHelpers.SetReference(slotMachine, "sound", sound);

            EditorSceneManager.SaveScene(scene, ProjectPaths.GameScene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ProjectPaths.GameScene, true) };
        }

        private static SymbolView CreateSymbolPrefab(GameConfig config, AnimatorController symbolAnimator)
        {
            var gameObject = new GameObject("Symbol", typeof(RectTransform), typeof(Image), typeof(Animator));
            var rect = gameObject.GetComponent<RectTransform>();
            var image = gameObject.GetComponent<Image>();
            var animator = gameObject.GetComponent<Animator>();

            rect.sizeDelta = new Vector2(96f, 96f);
            image.sprite = config.Symbols[0].Sprite;
            image.raycastTarget = false;
            animator.runtimeAnimatorController = symbolAnimator;

            SymbolView view = gameObject.AddComponent<SymbolView>();
            EditorHelpers.SetReference(view, "image", image);
            EditorHelpers.SetReference(view, "animator", animator);
            EditorHelpers.SetReference(view, "rectTransform", rect);

            return SavePrefab(gameObject).GetComponent<SymbolView>();
        }

        private static GameObject CreateReelPrefab(SymbolView symbolPrefab)
        {
            // RectMask2D hides the symbols outside the reel window.
            var gameObject = new GameObject("Reel", typeof(RectTransform), typeof(RectMask2D));
            gameObject.GetComponent<RectTransform>().sizeDelta = ReelSize;
            var views = new Object[ViewsPerReel];

            for (int i = 0; i < ViewsPerReel; i++)
            {
                var symbol = (GameObject)PrefabUtility.InstantiatePrefab(symbolPrefab.gameObject, gameObject.transform);
                symbol.name = "Symbol " + (i + 1);
                views[i] = symbol.GetComponent<SymbolView>();
            }

            EditorHelpers.SetReferences(gameObject.AddComponent<ReelController>(), "views", views);
            return SavePrefab(gameObject);
        }

        private static GameObject SavePrefab(GameObject gameObject)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(gameObject, ProjectPaths.Prefabs + gameObject.name + ".prefab");
            Object.DestroyImmediate(gameObject);
            return prefab;
        }

        private static void CreateCamera()
        {
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.gameObject.tag = "MainCamera";
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
        }

        /// <summary>The EventSystem sends mouse and touch clicks to the buttons.</summary>
        private static void CreateEventSystem()
        {
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem));

            // Unity has an old and a new input system. We add the part that fits this project's settings.
            Type inputModule = typeof(StandaloneInputModule);
#if ENABLE_INPUT_SYSTEM
            inputModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem") ?? inputModule;
#endif
            eventSystem.AddComponent(inputModule);
        }

        private static Transform CreateCanvas()
        {
            var gameObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            gameObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

            // "Expand" keeps the whole game visible on every screen shape.
            var scaler = gameObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ScreenSize;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return gameObject.transform;
        }

        private static Object[] CreateReels(Transform machine, GameObject reelPrefab)
        {
            // Order matters: the white reel background, then the symbols, then the machine frame on top.
            UIFactory.CreateImage("ReelBackground", machine, "ReelBackground", Vector2.zero, MachineSize);
            var reels = new Object[ReelCount];

            for (int i = 0; i < ReelCount; i++)
            {
                var reel = (GameObject)PrefabUtility.InstantiatePrefab(reelPrefab, machine);
                reel.name = "Reel " + (i + 1);
                reel.GetComponent<RectTransform>().anchoredPosition = FromTopLeft(ReelLeft[i], ReelTop, ReelSize);
                reels[i] = reel.GetComponent<ReelController>();
            }

            UIFactory.CreateImage("Frame", machine, "MachineFrame", Vector2.zero, MachineSize);

            // Two small arrows show the win line.
            float lineY = FromTopLeft(0f, ReelTop, ReelSize).y;
            var arrowSize = new Vector2(20f, 20f);
            UIFactory.CreateImage("WinLineLeft", machine, "ArrowRightNormal", new Vector2(-193f, lineY), arrowSize);
            UIFactory.CreateImage("WinLineRight", machine, "ArrowLeftNormal", new Vector2(203f, lineY), arrowSize);
            return reels;
        }

        /// <summary>Changes a position in the machine picture into a UI position measured from the middle.</summary>
        private static Vector2 FromTopLeft(float left, float top, Vector2 size)
        {
            return new Vector2(left + size.x / 2f - MachineSize.x / 2f, MachineSize.y / 2f - top - size.y / 2f);
        }

        private static LeverController CreateLever(Transform machine)
        {
            var size = new Vector2(92f, 328f);
            Image image = UIFactory.CreateImage("Lever", machine, "LeverUp", FromTopLeft(673f, 296f, size), size);
            image.raycastTarget = true;

            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            UIFactory.DisableKeyboardNavigation(button);

            LeverController lever = image.gameObject.AddComponent<LeverController>();
            EditorHelpers.SetReference(lever, "button", button);
            EditorHelpers.SetReference(lever, "image", image);
            EditorHelpers.SetReference(lever, "upSprite", EditorHelpers.LoadSprite("LeverUp"));
            EditorHelpers.SetReference(lever, "downSprite", EditorHelpers.LoadSprite("LeverDown"));
            return lever;
        }

        private static void CreatePaytable(Transform canvas, GameConfig config)
        {
            Transform panel = UIFactory.CreatePanel("Paytable", canvas, "Panel",
                new Vector2(-752f, 0f), new Vector2(370f, 900f)).transform;
            UIFactory.CreateText("Title", panel, "3 IN A ROW", 38, Gold, new Vector2(0f, 385f), new Vector2(340f, 60f));

            for (int i = 0; i < config.Symbols.Count; i++)
            {
                SymbolData symbol = config.Symbols[i];
                float y = 290f - i * 108f;
                Image icon = UIFactory.CreateImage(symbol.DisplayName, panel, "SymbolWild",
                    new Vector2(-85f, y), new Vector2(92f, 92f));
                icon.sprite = symbol.Sprite;
                UIFactory.CreateText(symbol.DisplayName + " Payout", panel, "x " + symbol.PayoutMultiplier, 44, Color.white,
                    new Vector2(65f, y), new Vector2(180f, 60f));
            }

            string rules = "WILD REPLACES\nANY SYMBOL\n\n" + config.WildsNeededForFreeSpins + " WILDS OR MORE:\n"
                           + config.FreeSpinsAwarded + " FREE SPINS";
            UIFactory.CreateText("Rules", panel, rules, 26, Gold, new Vector2(0f, -325f), new Vector2(340f, 180f));
        }

        private static SlotUI CreateGameUI(Transform canvas)
        {
            // Message box on the front of the machine. It is a child of the canvas, not of the machine,
            // because text inside a scaled object looks blurry.
            var boxSize = new Vector2(692f, 218f);
            Image box = UIFactory.CreatePanel("MessageBox", canvas, "Box", new Vector2(-67f, -413f), boxSize);
            box.pixelsPerUnitMultiplier = 1.2f;
            Text message = UIFactory.CreateText("Message", box.transform, "", 42, Color.white, new Vector2(0f, 47f), new Vector2(660f, 70f));
            Text win = UIFactory.CreateText("Win", box.transform, "WIN 0", 66, Gold, new Vector2(0f, -35f), new Vector2(660f, 90f));

            // Control panel on the right.
            Transform panel = UIFactory.CreatePanel("Controls", canvas, "Panel",
                new Vector2(752f, 0f), new Vector2(370f, 900f)).transform;
            Text balance = CreateNumberBox(panel, "COINS", 345f, 300f);
            Text bet = CreateNumberBox(panel, "BET", 145f, 150f);
            Text freeSpins = CreateNumberBox(panel, "FREE SPINS", -55f, 150f);

            var arrowSize = new Vector2(72f, 72f);
            Button betDown = UIFactory.CreateSpriteButton("BetDown", panel, "ArrowLeft", new Vector2(-122f, 85f), arrowSize);
            Button betUp = UIFactory.CreateSpriteButton("BetUp", panel, "ArrowRight", new Vector2(122f, 85f), arrowSize);
            Button spin = UIFactory.CreateTextButton("Spin", panel, "SPIN", 60, new Vector2(0f, -250f), new Vector2(310f, 130f));
            Button cashOut = UIFactory.CreateSpriteButton("CashOut", panel, "Close", new Vector2(-105f, -372f), arrowSize);
            UIFactory.CreateText("CashOutLabel", panel, "CASH OUT", 28, Color.white, new Vector2(40f, -372f), new Vector2(200f, 60f));

            SlotUI ui = canvas.gameObject.AddComponent<SlotUI>();
            EditorHelpers.SetReference(ui, "balanceText", balance);
            EditorHelpers.SetReference(ui, "betText", bet);
            EditorHelpers.SetReference(ui, "freeSpinsText", freeSpins);
            EditorHelpers.SetReference(ui, "messageText", message);
            EditorHelpers.SetReference(ui, "winText", win);
            EditorHelpers.SetReference(ui, "spinButton", spin);
            EditorHelpers.SetReference(ui, "betDownButton", betDown);
            EditorHelpers.SetReference(ui, "betUpButton", betUp);
            EditorHelpers.SetReference(ui, "cashOutButton", cashOut);
            return ui;
        }

        /// <summary>A title with a box under it that shows a number.</summary>
        private static Text CreateNumberBox(Transform panel, string title, float titleY, float width)
        {
            UIFactory.CreateText(title + " Title", panel, title, 32, Gold, new Vector2(0f, titleY + 5f), new Vector2(340f, 50f));
            var size = new Vector2(width, 80f);
            Image box = UIFactory.CreatePanel(title + " Box", panel, "Box", new Vector2(0f, titleY - 60f), size);
            return UIFactory.CreateText("Value", box.transform, "0", 42, Color.white, Vector2.zero, size);
        }

        private static ConfirmPopup CreatePopup(Transform canvas)
        {
            // A dark full-screen picture. It also blocks clicks on the game behind the popup.
            RectTransform overlay = UIFactory.CreateRect("Popup", canvas, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(overlay);
            overlay.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);

            Transform window = UIFactory.CreatePanel("Window", overlay, "Panel", Vector2.zero, new Vector2(900f, 460f)).transform;
            Text question = UIFactory.CreateText("Question", window, "", 46, Color.white, new Vector2(0f, 80f), new Vector2(820f, 200f));
            var buttonSize = new Vector2(320f, 122f);
            Button yes = UIFactory.CreateSpriteButton("Yes", window, "Yes", new Vector2(-190f, -120f), buttonSize, false);
            Button no = UIFactory.CreateSpriteButton("No", window, "No", new Vector2(190f, -120f), buttonSize, false);

            ConfirmPopup popup = overlay.gameObject.AddComponent<ConfirmPopup>();
            EditorHelpers.SetReference(popup, "questionText", question);
            EditorHelpers.SetReference(popup, "yesButton", yes);
            EditorHelpers.SetReference(popup, "noButton", no);
            overlay.gameObject.SetActive(false);
            return popup;
        }

        private static SoundManager CreateSoundManager()
        {
            var gameObject = new GameObject("SoundManager");
            AudioSource effects = gameObject.AddComponent<AudioSource>();
            effects.playOnAwake = false;

            AudioSource spinLoop = gameObject.AddComponent<AudioSource>();
            spinLoop.playOnAwake = false;
            spinLoop.loop = true;
            spinLoop.clip = LoadSound("SpinLoop");

            SoundManager sound = gameObject.AddComponent<SoundManager>();
            EditorHelpers.SetReference(sound, "effectsSource", effects);
            EditorHelpers.SetReference(sound, "spinLoopSource", spinLoop);
            EditorHelpers.SetReference(sound, "leverClip", LoadSound("Lever"));
            EditorHelpers.SetReference(sound, "reelStopClip", LoadSound("ReelStop"));
            EditorHelpers.SetReference(sound, "winClip", LoadSound("Win"));
            EditorHelpers.SetReference(sound, "jackpotClip", LoadSound("Jackpot"));
            return sound;
        }

        private static AudioClip LoadSound(string name) => EditorHelpers.Load<AudioClip>(ProjectPaths.Sounds + name + ".wav");
    }
}
