using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FullLite
{
    public static class DemoUiBuilder
    {
        private const string TexturePath = "Assets/Textures/SharedColorTex.png";
        private const string HomePrefabPath = "Assets/Prefabs/DemoPanel.prefab";
        private const string SecondPrefabPath = "Assets/Prefabs/SecondPanel.prefab";

        [MenuItem("FullLite/Create Demo Panels", false, 1)]
        public static void CreateDemoPanels()
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Textures"));
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Prefabs"));

            var t_sprite = CreateSharedTexture();
            CreateHomePanel(t_sprite);
            CreateSecondPanel(t_sprite);
            SetupActiveScene();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog(
                "FullLite",
                "已生成 SharedColorTex、DemoPanel、SecondPanel，并在当前场景放入 GameEntry。\n直接 Play，点按钮即可跳转。",
                "确定");
        }

        private static Sprite CreateSharedTexture()
        {
            var t_texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            var t_colors = new Color[64 * 64];
            for (int i = 0; i < t_colors.Length; i++)
            {
                t_colors[i] = new Color(0.85f, 0.52f, 0.22f, 1f);
            }

            t_texture.SetPixels(t_colors);
            t_texture.Apply();
            var t_fullPath = Path.Combine(Application.dataPath, "Textures", "SharedColorTex.png");
            File.WriteAllBytes(t_fullPath, t_texture.EncodeToPNG());
            Object.DestroyImmediate(t_texture);

            AssetDatabase.ImportAsset(TexturePath);
            var t_importer = AssetImporter.GetAtPath(TexturePath) as TextureImporter;
            if (t_importer != null)
            {
                t_importer.textureType = TextureImporterType.Sprite;
                t_importer.spriteImportMode = SpriteImportMode.Single;
                t_importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(TexturePath);
        }

        private static void CreateHomePanel(Sprite banner)
        {
            var t_root = CreatePanelRoot("DemoPanel", new Color(0.96f, 0.91f, 0.82f, 1f));
            CreateBanner(t_root.transform, banner);
            var t_title = CreateText(t_root.transform, "Title", "首页", 48, new Color(0.35f, 0.18f, 0.05f, 1f), new Vector2(0f, 80f));
            var t_version = CreateText(t_root.transform, "Version", "resVersion: editor", 28, new Color(0.35f, 0.25f, 0.15f, 1f), new Vector2(0f, 10f));
            var t_button = CreateButton(t_root.transform, "JumpButton", "打开第二页", new Vector2(0f, -160f));
            var t_view = t_root.AddComponent<DemoPanelView>();
            t_view.TitleText = t_title;
            t_view.VersionText = t_version;
            t_view.JumpButton = t_button;
            SavePrefab(t_root, HomePrefabPath);
        }

        private static void CreateSecondPanel(Sprite banner)
        {
            var t_root = CreatePanelRoot("SecondPanel", new Color(0.82f, 0.90f, 0.96f, 1f));
            CreateBanner(t_root.transform, banner);
            var t_title = CreateText(t_root.transform, "Title", "第二页", 48, new Color(0.08f, 0.22f, 0.40f, 1f), new Vector2(0f, 80f));
            var t_button = CreateButton(t_root.transform, "BackButton", "返回首页", new Vector2(0f, -160f));
            var t_view = t_root.AddComponent<SecondPanelView>();
            t_view.TitleText = t_title;
            t_view.BackButton = t_button;
            SavePrefab(t_root, SecondPrefabPath);
        }

        private static GameObject CreatePanelRoot(string name, Color color)
        {
            var t_root = new GameObject(name, typeof(RectTransform), typeof(Image));
            var t_rect = t_root.GetComponent<RectTransform>();
            t_rect.anchorMin = Vector2.zero;
            t_rect.anchorMax = Vector2.one;
            t_rect.offsetMin = Vector2.zero;
            t_rect.offsetMax = Vector2.zero;
            t_root.GetComponent<Image>().color = color;
            return t_root;
        }

        private static void CreateBanner(Transform parent, Sprite sprite)
        {
            var t_go = new GameObject("Banner", typeof(RectTransform), typeof(Image));
            t_go.transform.SetParent(parent, false);
            var t_rect = t_go.GetComponent<RectTransform>();
            t_rect.anchorMin = new Vector2(0.2f, 0.74f);
            t_rect.anchorMax = new Vector2(0.8f, 0.90f);
            t_rect.offsetMin = Vector2.zero;
            t_rect.offsetMax = Vector2.zero;
            var t_image = t_go.GetComponent<Image>();
            t_image.sprite = sprite;
            t_image.preserveAspect = true;
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize, Color color, Vector2 anchoredPos)
        {
            var t_go = new GameObject(name, typeof(RectTransform), typeof(Text));
            t_go.transform.SetParent(parent, false);
            var t_rect = t_go.GetComponent<RectTransform>();
            t_rect.anchorMin = new Vector2(0.5f, 0.5f);
            t_rect.anchorMax = new Vector2(0.5f, 0.5f);
            t_rect.sizeDelta = new Vector2(900, 80);
            t_rect.anchoredPosition = anchoredPos;
            var t_text = t_go.GetComponent<Text>();
            t_text.font = GetUiFont();
            t_text.fontSize = fontSize;
            t_text.alignment = TextAnchor.MiddleCenter;
            t_text.color = color;
            t_text.text = content;
            return t_text;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPos)
        {
            var t_go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            t_go.transform.SetParent(parent, false);
            var t_rect = t_go.GetComponent<RectTransform>();
            t_rect.anchorMin = new Vector2(0.5f, 0.5f);
            t_rect.anchorMax = new Vector2(0.5f, 0.5f);
            t_rect.sizeDelta = new Vector2(360, 80);
            t_rect.anchoredPosition = anchoredPos;
            t_go.GetComponent<Image>().color = new Color(0.22f, 0.42f, 0.68f, 1f);

            var t_labelGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            t_labelGo.transform.SetParent(t_go.transform, false);
            var t_labelRect = t_labelGo.GetComponent<RectTransform>();
            t_labelRect.anchorMin = Vector2.zero;
            t_labelRect.anchorMax = Vector2.one;
            t_labelRect.offsetMin = Vector2.zero;
            t_labelRect.offsetMax = Vector2.zero;
            var t_label = t_labelGo.GetComponent<Text>();
            t_label.font = GetUiFont();
            t_label.fontSize = 32;
            t_label.alignment = TextAnchor.MiddleCenter;
            t_label.color = Color.white;
            t_label.text = label;
            return t_go.GetComponent<Button>();
        }

        private static Font GetUiFont()
        {
            var t_font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (t_font == null)
            {
                t_font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return t_font;
        }

        private static void SavePrefab(GameObject source, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(source, path);
            Object.DestroyImmediate(source);
        }

        private static void SetupActiveScene()
        {
            var t_entry = GameObject.Find("GameEntry");
            if (t_entry == null)
            {
                t_entry = new GameObject("GameEntry");
            }

            if (t_entry.GetComponent<GameEntry>() == null)
            {
                t_entry.AddComponent<GameEntry>();
            }

            if (t_entry.GetComponent<PanelNavigator>() == null)
            {
                t_entry.AddComponent<PanelNavigator>();
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }
    }
}
