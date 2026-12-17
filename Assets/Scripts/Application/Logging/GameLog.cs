using System;
using System.Diagnostics;
using GreenFactory.Domain;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GreenFactory.Application
{
    /// <summary>
    /// Static diagnostic logging facade. Audit logs (D) are stripped when GF_VERBOSE is not defined.
    /// </summary>
    public static class GameLog
    {
        [Conditional("GF_VERBOSE")]
        public static void D(string tag, string evt, string data = "")
            => Debug.Log(LogLine.Format(tag, evt, data));

        public static void W(string tag, string evt, string data = "")
            => Debug.LogWarning(LogLine.Format(tag, evt, data));

        public static void E(string tag, string evt, Exception error, string data = "")
        {
            string errorType = error != null ? error.GetType().Name : "Unknown";
            Debug.LogError($"{LogLine.Format(tag, evt, data)} err={errorType}");
        }

        [Conditional("GF_VERBOSE")]
        public static void ConfigureStackTraceForVerbose()
        {
            UnityEngine.Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            UnityEngine.Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
        }
    }
}
