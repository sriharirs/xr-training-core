using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using XRTrainingCore;

namespace TurboTraining
{
    /// <summary>
    /// B6 (Plan B, OnGUI): instruction panel (step text, progress, timer, errors, hint),
    /// object name labels, and an end screen with restart (button, or press R).
    /// Put on the same object as ProcedureManager.
    /// </summary>
    public class TrainingHud : MonoBehaviour
    {
        [SerializeField] ProcedureManager manager;
        [SerializeField] bool showAimLabel = true;   // name of the object under the crosshair
        [SerializeField] bool showAllLabels = false; // names over every object (can overlap)
        [SerializeField] float labelDistance = 9f;

        Interactable[] items;
        GUIStyle body, title, hint, label, shadow;

        void Awake()
        {
            if (manager == null) manager = GetComponent<ProcedureManager>();
            if (manager == null) manager = FindObjectOfType<ProcedureManager>();
        }

        void Start()
        {
            items = FindObjectsOfType<Interactable>();
        }

        void Update()
        {
            if (manager != null && manager.IsFinished && RestartPressed()) manager.Restart();
        }

        void OnGUI()
        {
            if (manager == null) return;
            float s = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            EnsureStyles();

            if (showAimLabel) DrawAimLabel(s);
            if (showAllLabels) DrawLabels(s);

            ProcedureStep step = manager.CurrentStep;
            if (!manager.IsFinished && step != null)
            {
                GUI.Box(new Rect(12f, 12f, 480f, 160f), GUIContent.none);
                GUI.Label(new Rect(24f, 18f, 456f, 26f), "Step " + (manager.CurrentIndex + 1) + " of " + manager.StepCount, title);
                GUI.Label(new Rect(24f, 46f, 456f, 44f), step.instruction, body);
                GUI.Label(new Rect(24f, 94f, 456f, 22f),
                    "Time " + FormatTime(manager.Elapsed) + "     Errors " + manager.Errors + "     Hints " + manager.HintsUsed, body);
                if (!string.IsNullOrEmpty(manager.ActiveHint))
                    GUI.Label(new Rect(24f, 120f, 456f, 44f), "Hint: " + manager.ActiveHint, hint);
            }
            else if (manager.IsFinished)
            {
                float w = 470f, h = 260f;
                float x = (Screen.width / s - w) * 0.5f, y = (Screen.height / s - h) * 0.5f;
                GUI.Box(new Rect(x, y, w, h), GUIContent.none);
                GUI.Label(new Rect(x + 16f, y + 12f, w - 32f, 30f), manager.Passed ? "Complete: PASSED" : "Complete: NOT PASSED", title);
                GUI.Label(new Rect(x + 16f, y + 54f, w - 32f, 26f), "Score " + manager.Score + " / 100     (pass at " + manager.PassScore + ")", title);
                GUI.Label(new Rect(x + 16f, y + 96f, w - 32f, 26f), "Time " + FormatTime(manager.Elapsed) + "     (target " + FormatTime(manager.TargetSeconds) + ")", body);
                GUI.Label(new Rect(x + 16f, y + 124f, w - 32f, 26f), "Errors " + manager.Errors + "     Hints used " + manager.HintsUsed, body);
                GUI.Label(new Rect(x + 16f, y + 160f, w - 32f, 26f), "Press R to restart", body);
                if (GUI.Button(new Rect(x + w - 136f, y + h - 48f, 120f, 32f), "Restart")) manager.Restart();
            }
        }

        void DrawAimLabel(float s)
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            RaycastHit hit;
            if (!Physics.Raycast(cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), out hit, labelDistance)) return;
            Interactable item = hit.collider.GetComponentInParent<Interactable>();
            if (item == null || string.IsNullOrEmpty(item.DisplayName)) return;

            string text = item.DisplayName + "   [F]";
            Rect r = new Rect(Screen.width * 0.5f / s - 140f, Screen.height * 0.5f / s + 14f, 280f, 22f);
            GUI.Label(new Rect(r.x + 1f, r.y + 1f, r.width, r.height), text, shadow);
            GUI.Label(r, text, label);
        }

        void DrawLabels(float s)
        {
            Camera cam = Camera.main;
            if (cam == null || items == null) return;
            foreach (Interactable item in items)
            {
                if (item == null || string.IsNullOrEmpty(item.DisplayName)) continue;
                Vector3 p = cam.WorldToScreenPoint(item.transform.position + Vector3.up * 0.45f);
                if (p.z <= 0f || p.z > labelDistance) continue;
                Rect r = new Rect(p.x / s - 90f, (Screen.height - p.y) / s - 10f, 180f, 20f);
                GUI.Label(new Rect(r.x + 1f, r.y + 1f, r.width, r.height), item.DisplayName, shadow);
                GUI.Label(r, item.DisplayName, label);
            }
        }

        static string FormatTime(float seconds)
        {
            int t = Mathf.FloorToInt(seconds);
            return (t / 60).ToString("00") + ":" + (t % 60).ToString("00");
        }

        static bool RestartPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.R);
#endif
        }

        void EnsureStyles()
        {
            if (body != null) return;
            body = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
            title = new GUIStyle(body) { fontSize = 20, fontStyle = FontStyle.Bold };
            hint = new GUIStyle(body);
            hint.normal.textColor = new Color(1f, 0.85f, 0.3f);
            label = new GUIStyle(body) { alignment = TextAnchor.MiddleCenter, fontSize = 13, wordWrap = false };
            label.normal.textColor = Color.white;
            shadow = new GUIStyle(label);
            shadow.normal.textColor = Color.black;
        }
    }
}