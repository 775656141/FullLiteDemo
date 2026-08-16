using UnityEngine;

namespace FullLite
{
    public class PanelNavigator : MonoBehaviour
    {
        public static PanelNavigator Instance { get; private set; }

        private RectTransform CanvasRoot;
        private LoaderModeHud ModeHud;
        private GameObject HomePanel;
        private GameObject OpenedSecondPanel;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void OpenHome()
        {
            EnsureCanvas();
            if (HomePanel == null)
            {
                HomePanel = Spawn(AssetLocationMap.LocationDemoPanel);
            }

            if (HomePanel == null)
            {
                Debug.LogError("[FullLite] 打不开首页，请先执行 FullLite/Create Demo Panels");
                RefreshModeHud();
                return;
            }

            HomePanel.SetActive(true);
            CloseSecond();
            RefreshModeHud();
        }

        public void OpenSecond()
        {
            EnsureCanvas();
            if (HomePanel != null)
            {
                HomePanel.SetActive(false);
            }
            if (OpenedSecondPanel == null)
            {
                OpenedSecondPanel = Spawn(AssetLocationMap.LocationSecondPanel);
            }

            if (OpenedSecondPanel == null)
            {
                Debug.LogError("[FullLite] 打不开第二页，请先执行 FullLite/Create Demo Panels");
                if (HomePanel != null)
                {
                    HomePanel.SetActive(true);
                }
                return;
            }

            OpenedSecondPanel.SetActive(true);
            RefreshModeHud();
        }

        public void BackToHome()
        {
            CloseSecond();
            if (HomePanel != null)
            {
                HomePanel.SetActive(true);
            }

            RefreshModeHud();
        }

        private void CloseSecond()
        {
            if (OpenedSecondPanel != null)
            {
                Destroy(OpenedSecondPanel);
                OpenedSecondPanel = null;
            }

            AssetLoadService.Unload(AssetLocationMap.LocationSecondPanel);
        }

        private GameObject Spawn(string location)
        {
            var t_prefab = AssetLoadService.Load<GameObject>(location);
            if (t_prefab == null)
            {
                return null;
            }

            var t_instance = Instantiate(t_prefab, CanvasRoot);
            t_instance.name = t_prefab.name;
            Stretch(t_instance.transform as RectTransform);
            return t_instance;
        }

        private void EnsureCanvas()
        {
            if (CanvasRoot != null)
            {
                return;
            }

            var t_canvas = FindObjectOfType<Canvas>();
            if (t_canvas == null)
            {
                var t_canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
                t_canvas = t_canvasGo.GetComponent<Canvas>();
                t_canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                var t_scaler = t_canvasGo.GetComponent<UnityEngine.UI.CanvasScaler>();
                t_scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                t_scaler.referenceResolution = new Vector2(1920, 1080);
            }

            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var t_eventGo = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
                t_eventGo.transform.SetParent(t_canvas.transform.parent, false);
            }

            CanvasRoot = t_canvas.transform as RectTransform;
            ModeHud = LoaderModeHud.Attach(CanvasRoot);
        }

        private void RefreshModeHud()
        {
            if (ModeHud == null && CanvasRoot != null)
            {
                ModeHud = LoaderModeHud.Attach(CanvasRoot);
            }

            if (ModeHud != null)
            {
                ModeHud.Refresh();
                ModeHud.transform.SetAsLastSibling();
            }
        }

        private static void Stretch(RectTransform rect)
        {
            if (rect == null)
            {
                return;
            }

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
        }
    }
}
