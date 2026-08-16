using UnityEngine;
using UnityEngine.UI;

namespace FullLite
{
    public class DemoPanelView : MonoBehaviour
    {
        public Text TitleText;
        public Text VersionText;
        public Button JumpButton;

        private void Awake()
        {
            if (JumpButton != null)
            {
                JumpButton.onClick.AddListener(OnJump);
            }
        }

        private void OnEnable()
        {
            if (TitleText != null)
            {
                TitleText.text = "首页";
            }

            if (VersionText != null)
            {
                VersionText.text = $"resVersion: {AssetLoadService.ResVersion}";
            }
        }

        private void OnDestroy()
        {
            if (JumpButton != null)
            {
                JumpButton.onClick.RemoveListener(OnJump);
            }
        }

        private void OnJump()
        {
            if (PanelNavigator.Instance != null)
            {
                PanelNavigator.Instance.OpenSecond();
            }
        }
    }
}
