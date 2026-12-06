using System;
using System.Collections.Generic;
using UnityEngine;
using XRTrainingCore;

namespace TurboTraining
{
    /// <summary>
    /// B5: the procedure state machine. Listens to Interactable.OnActivated(id).
    /// Correct action: advance. Wrong action: count an error; every second error shows the hint.
    /// When the last step is done it stops, scores the run (B7), saves the session log (B8) and raises Finished.
    /// </summary>
    public class ProcedureManager : MonoBehaviour
    {
        [Header("Scoring (B7)")]
        [SerializeField] float targetSeconds = 120f;
        [SerializeField] int passScore = 70;

        public event Action StepChanged;
        public event Action Finished;

        List<ProcedureStep> steps = new List<ProcedureStep>();
        SessionLogger logger;
        int current;
        bool running;

        public int StepCount => steps.Count;
        public int CurrentIndex => current;
        public ProcedureStep CurrentStep => current < steps.Count ? steps[current] : null;
        public int Errors { get; private set; }
        public int HintsUsed { get; private set; }
        public float Elapsed { get; private set; }
        public bool IsRunning => running;
        public bool IsFinished { get; private set; }
        public string ActiveHint { get; private set; }
        public int Score { get; private set; }
        public int PassScore => passScore;
        public float TargetSeconds => targetSeconds;
        public bool Passed => IsFinished && Score >= passScore;
        public string LastLogPath { get; private set; }

        /// <summary>100, minus 5 per error, minus 2 per hint, minus 1 per 10 s over the target time. Minimum 0.</summary>
        public static int CalculateScore(int errors, int hints, float elapsed, float target)
        {
            float over = Mathf.Max(0f, elapsed - target);
            return Mathf.Max(0, 100 - 5 * errors - 2 * hints - Mathf.FloorToInt(over / 10f));
        }

        void OnEnable() { Interactable.OnActivated += HandleActivated; }
        void OnDisable() { Interactable.OnActivated -= HandleActivated; }
        void Start() { Restart(); }
        void Update() { if (running) Elapsed += Time.deltaTime; }

        [ContextMenu("Restart")]
        public void Restart()
        {
            steps = ProcedureData.CreateDefault();
            current = 0;
            Errors = 0;
            HintsUsed = 0;
            Elapsed = 0f;
            ActiveHint = null;
            Score = 0;
            IsFinished = false;
            running = true;
            LastLogPath = null;
            logger = new SessionLogger();
            logger.Log("started", "session", "ok");
            logger.Log("started", CurrentStep.stepId, "ok");
            LogCurrentStep();
            if (StepChanged != null) StepChanged();
        }

        void HandleActivated(string id)
        {
            if (!running) return;
            ProcedureStep step = CurrentStep;

            if (id == step.requiredInteractableId)
            {
                Debug.Log("[Procedure] Correct: " + step.stepId + " (" + id + ")");
                logger.Log("completed", step.stepId, "ok", id, Elapsed);
                ActiveHint = null;
                current++;
                if (current >= steps.Count)
                {
                    Finish();
                    return;
                }
                logger.Log("started", CurrentStep.stepId, "ok", "", Elapsed);
                LogCurrentStep();
                if (StepChanged != null) StepChanged();
            }
            else
            {
                Errors++;
                logger.Log("failed", step.stepId, "wrong_action", id, Elapsed);
                Debug.Log("[Procedure] Wrong action: clicked '" + id + "', expected '" + step.requiredInteractableId + "'. Errors: " + Errors);
                if (Errors % 2 == 0)
                {
                    HintsUsed++;
                    logger.Log("hint", step.stepId, "shown", "", Elapsed);
                    ActiveHint = step.hint;
                    Debug.Log("[Procedure] Hint: " + step.hint);
                }
                if (StepChanged != null) StepChanged();
            }
        }

        void Finish()
        {
            running = false;
            IsFinished = true;
            Score = CalculateScore(Errors, HintsUsed, Elapsed, targetSeconds);
            Debug.Log("[Procedure] COMPLETE. Time " + Elapsed.ToString("F1") + " s, errors " + Errors + ", hints " + HintsUsed +
                      ", score " + Score + " (" + (Passed ? "PASSED" : "NOT PASSED") + ")");
            logger.Log("completed", "session", Passed ? "pass" : "fail", "", Elapsed);
            LastLogPath = logger.Export(Elapsed, Errors, HintsUsed, Score, Passed);
            Debug.Log("[Procedure] Log saved: " + LastLogPath);
            if (Finished != null) Finished();
            if (StepChanged != null) StepChanged();
        }

        void LogCurrentStep()
        {
            Debug.Log("[Procedure] Step " + (current + 1) + " of " + steps.Count + ": " + CurrentStep.instruction);
        }
    }
}