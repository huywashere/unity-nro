using System.Collections;

namespace Game1
{
    internal static class WebGLRoutine
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        internal static void Run(IEnumerator routine)
        {
            // Coroutines keep delayed mod actions on Unity's main loop. C#
            // threads are unavailable in the WebGL player.
            Main.main.StartCoroutine(routine);
        }
#endif
    }
}
