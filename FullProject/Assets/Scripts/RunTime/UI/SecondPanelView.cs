using UnityEngine;
using UnityEngine.UI;

namespace FullLite
{
    public class SecondPanelView : MonoBehaviour
    {
        public Text TitleText;
        public Button BackButton;

        private void Awake()
        {
            if (BackButton != null)
            {
                BackButton.onClick.AddListener(OnBack);
            }
        }

        private void OnEnable()
        {
            if (TitleText != null)
            {
                TitleText.text = "第二页";
            }
        }

        private void OnDestroy()
        {
            if (BackButton != null)
            {
                BackButton.onClick.RemoveListener(OnBack);
            }
        }

        private void OnBack()
        {
            if (PanelNavigator.Instance != null)
            {
                PanelNavigator.Instance.BackToHome();
            }
        }
    }
}
