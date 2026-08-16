using System.Collections;

namespace FullLite
{
    public class UpdateDecision
    {
        public bool NeedForceAppUpdate;
        public bool NeedCodeUpdate;
        public bool NeedAssetUpdate;
    }

    public interface IUpdateService
    {
        UpdateDecision Decision { get; }

        IEnumerator Check();

        IEnumerator UpdateCode();

        IEnumerator UpdateAssets();

        IEnumerator Apply();
    }
}
