using System;
using UnityEngine;

namespace Game1
{
	public class ipKeyboard
	{
		private static TouchScreenKeyboard tk;

		public static int TEXT;

		public static int NUMBERIC = 1;

		public static int PASS = 2;

		private static Command act;

		public static void openKeyBoard(string caption, int type, string text, Command action)
		{
			act = action;
#if UNITY_WEBGL && !UNITY_EDITOR
			WebInputBridge.Open(text, type, 256, caption, 2);
			return;
#endif
			TouchScreenKeyboardType keyboardType = ((type == 0 || type == 2) ? TouchScreenKeyboardType.ASCIICapable : TouchScreenKeyboardType.NumberPad);
			TouchScreenKeyboard.hideInput = false;
			tk = TouchScreenKeyboard.Open(text, keyboardType, autocorrection: false, multiline: false, type == 2, alert: false, caption);
		}

		public static void update()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (WebInputBridge.IsSubmitted(2))
			{
				string value = WebInputBridge.Read(2);
				WebInputBridge.Close(2);
				act?.perform(value);
			}
			return;
#endif
			try
			{
				if (tk != null && tk.done)
				{
					if (act != null)
					{
						act.perform(tk.text);
					}
					tk.text = string.Empty;
					tk = null;
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
