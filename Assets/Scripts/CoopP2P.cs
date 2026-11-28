using System.Runtime.InteropServices;
using UnityEngine;

public static class P2P
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void RtcReset();
    [DllImport("__Internal")] static extern void RtcStart(int host);
    [DllImport("__Internal")] static extern void RtcSignal(string s);
    [DllImport("__Internal")] static extern string RtcTakeSignal();
    [DllImport("__Internal")] static extern int RtcOpen();
    [DllImport("__Internal")] static extern int RtcSend(string s, int reliable);
    [DllImport("__Internal")] static extern string RtcPoll();
    static bool Supported { get { return true; } }
#else
    static void RtcReset() { }
    static void RtcStart(int host) { }
    static void RtcSignal(string s) { }
    static string RtcTakeSignal() { return null; }
    static int RtcOpen() { return 0; }
    static int RtcSend(string s, int reliable) { return 0; }
    static string RtcPoll() { return null; }
    static bool Supported { get { return false; } }
#endif

    static string local; static float nextSig; static int tries; static bool on;

    public static bool Open { get { return on && RtcOpen() == 1; } }

    public static void Begin(bool host) { if (!Supported) return; End(); RtcReset(); RtcStart(host ? 1 : 0); on = true; }
    public static void End() { if (!on) return; on = false; local = null; tries = 0; RtcReset(); }
    public static void Signal(string b64) { if (on) RtcSignal(b64); }

    public static bool Send(string d) { return on && RtcSend(d, d.StartsWith("s|") || d.StartsWith("p|") ? 0 : 1) == 1; }

    public static string Poll() { return on ? RtcPoll() : null; }

    public static void Tick()
    {
        if (!on || RtcOpen() == 1) return;
        string s = RtcTakeSignal();
        if (!string.IsNullOrEmpty(s)) { local = s; tries = 0; nextSig = 0f; }
        if (local != null && tries < 12 && Time.unscaledTime >= nextSig) { nextSig = Time.unscaledTime + 2.5f; tries++; Coop.SendRaw("sig|" + local); }
    }
}
