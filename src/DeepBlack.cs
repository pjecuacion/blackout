using System;

namespace Blackout
{
    // Second layer of blackout: asks Windows to draw every colour as black.
    // It works on the final picture, so always-on-top widgets and the mouse
    // pointer go black too. Windows undoes it by itself if the app closes.
    internal static class DeepBlack
    {
        private static bool ready;

        public static bool Set(bool on)
        {
            try
            {
                if (!ready) ready = Native.MagInitialize();
                if (!ready) return false;
                float[] m = new float[25]; // 5 x 5 colour matrix, all zero = black
                m[18] = 1f;                // keep alpha
                m[24] = 1f;
                if (!on) { m[0] = 1f; m[6] = 1f; m[12] = 1f; } // identity = normal colours
                return Native.MagSetFullscreenColorEffect(m);
            }
            catch (DllNotFoundException) { return false; }
            catch (EntryPointNotFoundException) { return false; }
        }

        public static bool IsOn()
        {
            float[] m = new float[25];
            return ready && Native.MagGetFullscreenColorEffect(m) && m[0] == 0f && m[6] == 0f && m[12] == 0f;
        }
    }
}
