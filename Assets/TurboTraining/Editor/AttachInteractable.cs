using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using XRTrainingCore;

/// <summary>Step B3: adds the Interactable component (with its id) to the 9 clickable plant objects.</summary>
public static class AttachInteractables
{
    static readonly string[] Ids =
    {
        "lube_oil_gauge", "lube_pressure_gauge", "aux_pump_button", "driver_start_button", "vibration_panel",
        "seal_gas_valve", "suction_valve", "discharge_valve", "recycle_valve",
    };

    [MenuItem("Training/B3 Attach Interactables")]
    public static void Attach()
    {
        GameObject root = GameObject.Find("TurboCompressorPlant");
        if (root == null)
        {
            Debug.LogError("TurboCompressorPlant not found. Run Training > B2 Build Plant Blockout first.");
            return;
        }

        int count = 0;
        foreach (string id in Ids)
        {
            Transform t = root.transform.Find(id);
            if (t == null) { Debug.LogWarning("Not found: " + id); continue; }

            Interactable item = t.GetComponent<Interactable>();
            if (item == null) item = Undo.AddComponent<Interactable>(t.gameObject);

            SerializedObject so = new SerializedObject(item);
            so.FindProperty("id").stringValue = id;
            so.FindProperty("displayName").stringValue = id.Replace('_', ' ');
            so.ApplyModifiedProperties();
            count++;
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("B3 done: Interactable attached to " + count + " of " + Ids.Length + " objects. Save the scene with Ctrl+S.");
    }
}