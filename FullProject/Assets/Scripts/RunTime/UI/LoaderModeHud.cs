using UnityEngine;
using UnityEngine.UI;

namespace FullLite
{
    public class LoaderModeHud : MonoBehaviour
    {
        private Text ModeText;

        public static LoaderModeHud Attach(RectTransform canvasRoot)
        {
            if (canvasRoot == null)
            {
                return null;
            }

            var t_existed = canvasRoot.Find("LoaderModeHud");
            if (t_existed != null)
            {
                var t_hud = t_existed.GetComponent<LoaderModeHud>();
                if (t_hud == null)
                {
                    t_hud = t_existed.gameObject.AddComponent<LoaderModeHud>();
                }

                t_hud.EnsureText();
                t_hud.Refresh();
                return t_hud;
            }

            var t_go = new GameObject("LoaderModeHud", typeof(RectTransform), typeof(LoaderModeHud));
            t_go.transform.SetParent(canvasRoot, false);
            var t_rect = t_go.GetComponent<RectTransform>();
            t_rect.anchorMin = new Vector2(0f, 1f);
            t_rect.anchorMax = new Vector2(1f, 1f);
            t_rect.pivot = new Vector2(0.5f, 1f);
            t_rect.sizeDelta = new Vector2(0f, 56f);
            t_rect.anchoredPosition = Vector2.zero;

            var t_created = t_go.GetComponent<LoaderModeHud>();
            t_created.EnsureText();
            t_created.Refresh();
            t_go.transform.SetAsLastSibling();
            return t_created;
        }

        public void Refresh()
        {
            EnsureText();
            if (ModeText != null)
            {
                ModeText.text = BuildLabel();
            }
        }

        private void EnsureText()
        {
            if (ModeText != null)
            {
                return;
            }

            var t_textGo = transform.Find("Label");
            if (t_textGo == null)
            {
                t_textGo = new GameObject("Label", typeof(RectTransform), typeof(Text)).transform;
                t_textGo.SetParent(transform, false);
            }

            var t_rect = t_textGo.GetComponent<RectTransform>();
            t_rect.anchorMin = Vector2.zero;
            t_rect.anchorMax = Vector2.one;
            t_rect.offsetMin = new Vector2(24f, 0f);
            t_rect.offsetMax = new Vector2(-24f, 0f);

            ModeText = t_textGo.GetComponent<Text>();
            ModeText.font = GetUiFont();
            ModeText.fontSize = 26;
            ModeText.alignment = TextAnchor.MiddleLeft;
            ModeText.color = new Color(0.15f, 0.15f, 0.15f, 1f);
            ModeText.raycastTarget = false;
        }

        public static string BuildLabel()
        {
            var t_loader = AssetLoadService.Loader;
            if (t_loader is EditorAssetLoader)
            {
                return "加载模式: Editor    resVersion: editor";
            }

            if (t_loader is BundleAssetLoader)
            {
                var t_source = CdnConfig.UseRemoteHttp ? "AB / HTTP" : "AB / 本地CDN";
                return $"加载模式: {t_source}    resVersion: {AssetLoadService.ResVersion}";
            }

            return "加载模式: 未初始化";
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
    }
}
