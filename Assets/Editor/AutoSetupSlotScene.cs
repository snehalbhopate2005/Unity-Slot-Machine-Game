using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SlotMachineGame.EditorTools
{
    /// <summary>
    /// 1-Click Editor Tool that generates procedural symbol icons, sound effects,
    /// ScriptableObject assets, full Canvas UI hierarchy, 3 reels, prefabs, and saves the playable scene.
    /// </summary>
    public static class AutoSetupSlotScene
    {
        [MenuItem("Slot Machine/Auto Build Complete Scene")]
        public static void BuildCompleteScene()
        {
            EnsureDirectories();

            // 1. Generate Procedural Sound Effects
            AudioClip spinClip = CreateToneWav("Assets/Sounds/spin_start.wav", 440f, 660f, 0.25f);
            AudioClip stopClip = CreateToneWav("Assets/Sounds/reel_stop.wav", 320f, 220f, 0.12f);
            AudioClip winClip  = CreateToneWav("Assets/Sounds/jackpot_win.wav", 523.25f, 1046.50f, 0.55f);

            // 2. Create Symbol ScriptableObjects + Distinct Symbol Sprites
            List<SymbolData> symbolList = new List<SymbolData>
            {
                CreateSymbolAsset("Cherry", new Color(0.92f, 0.18f, 0.28f), 2, false, 35, 0),
                CreateSymbolAsset("Lemon",  new Color(0.96f, 0.82f, 0.12f), 3, false, 30, 1),
                CreateSymbolAsset("Bell",   new Color(0.96f, 0.52f, 0.10f), 5, false, 20, 2),
                CreateSymbolAsset("Seven",  new Color(0.18f, 0.68f, 0.98f), 10, false, 10, 3),
                CreateSymbolAsset("WILD",   new Color(0.58f, 0.22f, 0.95f), 15, true, 5, 4)
            };

            // 3. Create Clean 2D Scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            if (Camera.main != null)
            {
                Camera.main.backgroundColor = new Color(0.07f, 0.08f, 0.13f);
            }

            if (UnityEngine.Object.FindObjectOfType<EventSystem>() == null)
            {
                GameObject eventSystemObj = new GameObject("EventSystem");
                eventSystemObj.AddComponent<EventSystem>();
                eventSystemObj.AddComponent<StandaloneInputModule>();
            }

            // 4. Build Canvas
            GameObject canvasObj = new GameObject("SlotMachineCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            canvasObj.AddComponent<GraphicRaycaster>();

            GameObject bgPanel = CreatePanel(canvasObj.transform, "MachineFrame", new Vector2(860, 600), Vector2.zero, new Color(0.13f, 0.15f, 0.23f));
            CreateText(bgPanel.transform, "TitleText", "ROYAL SLOT MACHINE", 34, FontStyle.Bold, new Color(1f, 0.84f, 0.15f), new Vector2(0, 250), new Vector2(720, 50));
            CreateText(bgPanel.transform, "PaytableHint", "Cherry 2x | Lemon 3x | Bell 5x | Seven 10x | WILD 15x", 16, FontStyle.Normal, new Color(0.75f, 0.80f, 0.90f), new Vector2(0, 212), new Vector2(720, 30));

            GameObject reelsWindow = CreatePanel(bgPanel.transform, "ReelsWindow", new Vector2(680, 270), new Vector2(0, 40), new Color(0.06f, 0.07f, 0.11f));
            reelsWindow.AddComponent<RectMask2D>();
            CreatePanel(reelsWindow.transform, "PaylineHighlight", new Vector2(660, 88), Vector2.zero, new Color(1f, 0.85f, 0.1f, 0.22f));

            // 5. Create 3 Reels & Save Reel Prefab
            List<Reel> createdReels = new List<Reel>();
            float[] xOffsets = { -210f, 0f, 210f };

            for (int i = 0; i < 3; i++)
            {
                GameObject reelObj = CreatePanel(reelsWindow.transform, $"Reel_{i + 1}", new Vector2(180, 260), new Vector2(xOffsets[i], 0), new Color(0.11f, 0.13f, 0.19f));
                Reel reelComp = reelObj.AddComponent<Reel>();

                Image topImg = CreateSymbolImage(reelObj.transform, "TopSymbol", new Vector2(0, 85), new Color(1f, 1f, 1f, 0.45f));
                Image centerImg = CreateSymbolImage(reelObj.transform, "CenterSymbol", new Vector2(0, 0), Color.white);
                Image bottomImg = CreateSymbolImage(reelObj.transform, "BottomSymbol", new Vector2(0, -85), new Color(1f, 1f, 1f, 0.45f));

                reelComp.SetSlotImages(topImg, centerImg, bottomImg);
                EditorUtility.SetDirty(reelComp);
                createdReels.Add(reelComp);

                if (i == 0)
                {
                    PrefabUtility.SaveAsPrefabAsset(reelObj, "Assets/Prefabs/SlotReel.prefab");
                }
            }

            // 6. Status & HUD Texts
            Text statusText = CreateText(bgPanel.transform, "StatusText", "Press SPIN to play!", 24, FontStyle.Bold, Color.white, new Vector2(0, -135), new Vector2(740, 40));
            Text balanceText = CreateText(bgPanel.transform, "BalanceText", "Balance: $1000", 24, FontStyle.Bold, new Color(0.35f, 0.95f, 0.45f), new Vector2(-260, -215), new Vector2(240, 45));
            Text betText = CreateText(bgPanel.transform, "BetText", "Bet: $10", 24, FontStyle.Bold, new Color(0.45f, 0.85f, 1f), new Vector2(15, -215), new Vector2(160, 45));

            // 7. Control Buttons
            Button decBetBtn = CreateButton(bgPanel.transform, "DecreaseBetButton", "-", new Vector2(-85, -215), new Vector2(45, 45), new Color(0.85f, 0.30f, 0.30f));
            Button incBetBtn = CreateButton(bgPanel.transform, "IncreaseBetButton", "+", new Vector2(115, -215), new Vector2(45, 45), new Color(0.25f, 0.70f, 0.35f));
            Button spinBtn = CreateButton(bgPanel.transform, "SpinButton", "SPIN", new Vector2(265, -215), new Vector2(175, 58), new Color(0.95f, 0.65f, 0.10f));
            Button refillBtn = CreateButton(bgPanel.transform, "RefillButton", "Refill $1000", new Vector2(0, -270), new Vector2(160, 32), new Color(0.25f, 0.30f, 0.42f));

            // 8. Attach Managers & Wire Persistent UnityEvents
            GameObject managersObj = new GameObject("GameManagers");
            UIManager uiManager = managersObj.AddComponent<UIManager>();
            SlotMachineManager slotManager = managersObj.AddComponent<SlotMachineManager>();
            AudioSource audioSource = managersObj.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            uiManager.ConfigureUI(balanceText, betText, statusText, spinBtn, incBetBtn, decBetBtn);
            slotManager.ConfigureReferences(createdReels, symbolList, uiManager, audioSource, spinClip, stopClip, winClip);

            UnityEventTools.AddPersistentListener(spinBtn.onClick, slotManager.RequestSpin);
            UnityEventTools.AddPersistentListener(incBetBtn.onClick, slotManager.IncreaseBet);
            UnityEventTools.AddPersistentListener(decBetBtn.onClick, slotManager.DecreaseBet);
            UnityEventTools.AddPersistentListener(refillBtn.onClick, slotManager.ResetBalance);

            EditorUtility.SetDirty(uiManager);
            EditorUtility.SetDirty(slotManager);

            // 9. Configure WebGL Player Settings (Disable Compression so local/GitHub hosting works cleanly)
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;

            // 10. Save Scene & Register in Build Settings
            string scenePath = "Assets/Scenes/SlotMachineScene.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog(
                "Slot Machine Ready!",
                "Complete Slot Machine scene, symbols, prefab, and audio built successfully!\n\n1. Press Play (▶) to test the game.\n2. Go to File > Build Settings > WebGL > Build and save inside Build/WebGL folder.",
                "Let's Go!"
            );
        }

        private static void EnsureDirectories()
        {
            string[] dirs = { "Assets/UI/Symbols", "Assets/Scripts/Data", "Assets/Scenes", "Assets/Prefabs", "Assets/Animations", "Assets/Sounds", "Build/WebGL" };
            foreach (string d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        private static SymbolData CreateSymbolAsset(string name, Color color, int multiplier, bool isWild, int weight, int shapeType)
        {
            string texPath = $"Assets/UI/Symbols/{name}.png";
            Texture2D tex = new Texture2D(128, 128);
            Vector2 center = new Vector2(64f, 64f);

            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    bool isBorder = x < 6 || x >= 122 || y < 6 || y >= 122;
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    bool isInnerShape = false;

                    if (shapeType == 0) isInnerShape = dist < 34f; // Circle (Cherry)
                    else if (shapeType == 1) isInnerShape = Mathf.Abs(x - 64) + Mathf.Abs(y - 64) < 42; // Diamond (Lemon)
                    else if (shapeType == 2) isInnerShape = Mathf.Abs(x - 64) < 28 && Mathf.Abs(y - 64) < 34; // Block (Bell)
                    else if (shapeType == 3) isInnerShape = (y > 82 && x > 32 && x < 96) || (Mathf.Abs((x - 36) - (y - 30) * 0.7f) < 12 && y >= 30 && y <= 85); // 7 shape
                    else isInnerShape = (dist < 42f && dist > 22f) || dist < 12f; // Starburst target (WILD)

                    if (isBorder) tex.SetPixel(x, y, Color.white);
                    else if (isInnerShape) tex.SetPixel(x, y, Color.white);
                    else tex.SetPixel(x, y, color);
                }
            }
            tex.Apply();
            File.WriteAllBytes(texPath, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(texPath);

            TextureImporter importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.SaveAndReimport();
            }

            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
            string assetPath = $"Assets/Scripts/Data/{name}_Data.asset";
            SymbolData data = AssetDatabase.LoadAssetAtPath<SymbolData>(assetPath);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<SymbolData>();
                AssetDatabase.CreateAsset(data, assetPath);
            }

            data.symbolName = name;
            data.symbolSprite = sprite;
            data.payoutMultiplier = multiplier;
            data.isWild = isWild;
            data.spawnWeight = weight;
            EditorUtility.SetDirty(data);
            return data;
        }

        private static AudioClip CreateToneWav(string path, float startFreq, float endFreq, float duration)
        {
            int sampleRate = 22050;
            int sampleCount = Mathf.RoundToInt(sampleRate * duration);
            short[] samples = new short[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float progress = (float)i / sampleCount;
                float freq = Mathf.Lerp(startFreq, endFreq, progress);
                float envelope = 1f - progress;
                float wave = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope * 0.35f;
                samples[i] = (short)(wave * short.MaxValue);
            }

            using (FileStream fs = new FileStream(path, FileMode.Create))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                int byteRate = sampleRate * 2;
                int dataSize = sampleCount * 2;
                bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataSize);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)1);
                bw.Write(sampleRate);
                bw.Write(byteRate);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                bw.Write(dataSize);
                foreach (short s in samples) bw.Write(s);
            }

            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 size, Vector2 pos, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Image img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        private static Image CreateSymbolImage(Transform parent, string name, Vector2 pos, Color tint)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(74, 74);
            rt.anchoredPosition = pos;
            Image img = go.AddComponent<Image>();
            img.color = tint;
            return img;
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize, FontStyle style, Color color, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            Text txt = go.AddComponent<Text>();
            txt.text = content;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (txt.font == null) txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = color;
            return txt;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color bgColor)
        {
            GameObject go = CreatePanel(parent, name, size, pos, bgColor);
            Button btn = go.AddComponent<Button>();
            CreateText(go.transform, "Label", label, 20, FontStyle.Bold, Color.white, Vector2.zero, size);
            return btn;
        }
    }
}
