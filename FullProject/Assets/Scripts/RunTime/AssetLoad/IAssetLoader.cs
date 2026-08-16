using System.Collections;
using UnityEngine;

namespace FullLite
{
    public interface IAssetLoader
    {
        string ResVersion { get; }

        IEnumerator Initialize();

        T Load<T>(string location) where T : Object;

        void Unload(string location);
    }
}
