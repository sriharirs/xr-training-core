using TurboTraining;
using UnityEditor;
using UnityEngine;

/// <summary>Check for B4: prints the whole procedure to the Console, no Play mode needed.</summary>
public static class PrintProcedure
{
    [MenuItem("Training/B4 Print Procedure")]
    public static void Print()
    {
        var steps = ProcedureData.CreateDefault();
        Debug.Log("Procedure has " + steps.Count + " steps:");
        foreach (ProcedureStep step in steps)
            Debug.Log(step.stepId + ": " + step.instruction + "  [click: " + step.requiredInteractableId + "]");
    }
}
