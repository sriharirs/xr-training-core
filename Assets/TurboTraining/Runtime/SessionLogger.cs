using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace TurboTraining
{
    /// <summary>
    /// B8: records every event of a run (xAPI-style field names, not xAPI-certified) and exports it at the end:
    ///  - session_YYYYMMDD_HHMMSS.jsonl : one JSON object per line (actor, verb, object, stepId, result, timestamp, elapsedSeconds)
    ///  - sessions.csv                  : one summary row per run (used for the B9 learning curve)
    /// Files go to Application.persistentDataPath. The user id is anonymous (random, stored in PlayerPrefs).
    /// </summary>
    public class SessionLogger
    {
        [Serializable]
        class Entry
        {
            public string actor;
            public string verb;
            public string @object;
            public string stepId;
            public string result;
            public string timestamp;
            public float elapsedSeconds;
        }

        readonly string userId;
        readonly string sessionId;
        readonly List<string> lines = new List<string>();

        public string SessionId { get { return sessionId; } }

        public SessionLogger()
        {
            userId = PlayerPrefs.GetString("anon_user_id", "");
            if (string.IsNullOrEmpty(userId))
            {
                userId = Guid.NewGuid().ToString("N").Substring(0, 8);
                PlayerPrefs.SetString("anon_user_id", userId);
                PlayerPrefs.Save();
            }
            sessionId = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
        }

        public void Log(string verb, string stepId, string result, string objectId = "", float elapsed = 0f)
        {
            Entry entry = new Entry();
            entry.actor = userId;
            entry.verb = verb;
            entry.@object = objectId;
            entry.stepId = stepId;
            entry.result = result;
            entry.timestamp = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
            entry.elapsedSeconds = elapsed;
            lines.Add(JsonUtility.ToJson(entry));
        }

        /// <summary>Writes the event file and appends the summary row. Returns the event file path.</summary>
        public string Export(float seconds, int errors, int hints, int score, bool passed)
        {
            string dir = Application.persistentDataPath;
            string jsonl = Path.Combine(dir, "session_" + sessionId + ".jsonl");
            File.WriteAllLines(jsonl, lines.ToArray());

            string csv = Path.Combine(dir, "sessions.csv");
            if (!File.Exists(csv))
                File.WriteAllText(csv, "session_id,user_id,completion_seconds,errors,hints,score,passed\n");
            File.AppendAllText(csv, string.Format(CultureInfo.InvariantCulture, "{0},{1},{2:F1},{3},{4},{5},{6}\n",
                sessionId, userId, seconds, errors, hints, score, passed));
            return jsonl;
        }
    }
}
