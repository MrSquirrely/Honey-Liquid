using System;
using UnityEngine.SceneManagement;

namespace com.mrsquirrely.honeyliquid.Editor
{
    [Serializable]
    class SceneStateInfo
    {
        public string Path;
        public bool WasLoaded;

        public SceneStateInfo(Scene scene)
        {
            Path = scene.path;
            WasLoaded = scene.isLoaded;
        }
    }
}
