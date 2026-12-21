using System.Runtime.InteropServices;

namespace Game1
{
    internal static class WebInputBridge
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void NroInput_Open(string initialText, int inputType, int maxLength, string caption, int owner,
            int x, int y, int width, int height, int gameWidth, int gameHeight);

        [DllImport("__Internal")]
        private static extern int NroInput_HasChange(int owner);

        [DllImport("__Internal")]
        private static extern string NroInput_Read(int owner);

        [DllImport("__Internal")]
        private static extern int NroInput_IsSubmitted(int owner);

        [DllImport("__Internal")]
        private static extern void NroInput_Close(int owner);
#endif

        internal static void Open(string text, int type, int maxLength, string caption, int owner,
            int x = 0, int y = 0, int width = 0, int height = 0, int gameWidth = 0, int gameHeight = 0)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            NroInput_Open(text ?? string.Empty, type, maxLength, caption ?? string.Empty, owner,
                x, y, width, height, gameWidth, gameHeight);
#endif
        }

        internal static bool HasChange(int owner)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return NroInput_HasChange(owner) != 0;
#else
            return false;
#endif
        }

        internal static string Read(int owner)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return NroInput_Read(owner);
#else
            return string.Empty;
#endif
        }

        internal static bool IsSubmitted(int owner)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return NroInput_IsSubmitted(owner) != 0;
#else
            return false;
#endif
        }

        internal static void Close(int owner)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            NroInput_Close(owner);
#endif
        }
    }
}
