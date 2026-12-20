using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Game1
{
    // WebSocket messages are arbitrary TCP chunks, not NRO protocol messages.
    // This adapter restores the byte stream before the existing message handler runs.
    internal sealed class WebGLGameTransport
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern int NroWebSocket_Open(string url);
        [DllImport("__Internal")] private static extern int NroWebSocket_State(int id);
        [DllImport("__Internal")] private static extern int NroWebSocket_Available(int id);
        [DllImport("__Internal")] private static extern int NroWebSocket_Read(int id, byte[] target, int maximum);
        [DllImport("__Internal")] private static extern int NroWebSocket_Send(int id, byte[] source, int length);
        [DllImport("__Internal")] private static extern void NroWebSocket_Close(int id);
#endif
        private readonly List<byte> pending = new List<byte>();
        private readonly byte[] receiveBuffer = new byte[16384];
        private int id;

        public int State
        {
            get
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                return id == 0 ? 2 : NroWebSocket_State(id);
#else
                return 2;
#endif
            }
        }

        public void Open()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var page = new Uri(Application.absoluteURL);
            var scheme = page.Scheme == "https" ? "wss" : "ws";
            var endpoint = scheme + "://" + page.Authority + "/game-ws/";
            // The local static preview runs on a separate port from the local bridge.
            if (page.Host == "127.0.0.1" || page.Host == "localhost")
                endpoint = "ws://127.0.0.1:8765/game-ws/";
            id = NroWebSocket_Open(endpoint);
#endif
        }

        public void Poll()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            while (id != 0 && NroWebSocket_Available(id) > 0)
            {
                var count = NroWebSocket_Read(id, receiveBuffer, receiveBuffer.Length);
                if (count <= 0) break;
                if (pending.Count + count > 8 * 1024 * 1024)
                    throw new InvalidOperationException("NRO WebSocket receive buffer exceeded 8 MiB");
                for (var i = 0; i < count; i++) pending.Add(receiveBuffer[i]);
            }
#endif
        }

        public void Send(byte[] bytes)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (id == 0 || NroWebSocket_Send(id, bytes, bytes.Length) == 0)
                throw new InvalidOperationException("NRO WebSocket is closed");
#endif
        }

        public bool TryRead(sbyte[] key, bool encrypted, ref sbyte cursor, out Message message)
        {
            message = null;
            if (pending.Count < 3) return false;
            var next = cursor;
            var command = Decode(pending[0], key, encrypted, ref next);
            var extended = command == -32 || command == -66 || command == 11 ||
                           command == -67 || command == -74 || command == -87 || command == 66;
            var headerSize = extended ? 4 : 3;
            if (pending.Count < headerSize) return false;
            int length;
            if (extended)
            {
                var low = Decode(pending[1], key, encrypted, ref next) + 128;
                var middle = Decode(pending[2], key, encrypted, ref next) + 128;
                var high = Decode(pending[3], key, encrypted, ref next) + 128;
                length = ((high * 256) + middle) * 256 + low;
            }
            else
            {
                var high = Decode(pending[1], key, encrypted, ref next) & 255;
                var low = Decode(pending[2], key, encrypted, ref next) & 255;
                length = high * 256 + low;
            }
            if (length < 0 || length > 8 * 1024 * 1024)
                throw new InvalidOperationException("Invalid NRO message size: " + length);
            if (pending.Count < headerSize + length) return false;
            var data = new sbyte[length];
            for (var i = 0; i < length; i++)
                data[i] = Decode(pending[headerSize + i], key, encrypted, ref next);
            cursor = next;
            pending.RemoveRange(0, headerSize + length);
            message = new Message(command, data);
            return true;
        }

        private static sbyte Decode(byte value, sbyte[] key, bool encrypted, ref sbyte cursor)
        {
            if (!encrypted) return unchecked((sbyte)value);
            var result = unchecked((sbyte)(value ^ (byte)key[cursor]));
            cursor = (sbyte)((cursor + 1) % key.Length);
            return result;
        }

        public void Close()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (id != 0) NroWebSocket_Close(id);
#endif
            id = 0;
            pending.Clear();
        }
    }
}
