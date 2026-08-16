using System.Collections;
using UnityEngine;

namespace FullLite
{
    public class GameEntry : MonoBehaviour
    {
        public bool OverrideLoaderMode;
        public bool UseEditorLoader = true;

        private void Awake()
        {
            if (OverrideLoaderMode)
            {
                CdnConfig.UseEditorLoader = UseEditorLoader;
            }

            AssetLoadService.Setup();
            var t_navigator = gameObject.GetComponent<PanelNavigator>();
            if (t_navigator == null)
            {
                t_navigator = gameObject.AddComponent<PanelNavigator>();
            }

            StartCoroutine(Run(t_navigator));
        }

        private IEnumerator Run(PanelNavigator navigator)
        {
            yield return AssetLoadService.Prepare();
            navigator.OpenHome();
        }

        private void OnDestroy()
        {
            AssetLoadService.Shutdown();
        }
    }
}
