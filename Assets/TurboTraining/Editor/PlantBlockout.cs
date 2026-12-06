using UnityEditor;
using UnityEngine;

/// <summary>
/// Step B2: blocks out an illustrative turbo compressor plant from primitives.
/// Menu: Training > B2 Build Plant Blockout. Safe to run repeatedly. It only creates/replaces the 'TurboCompressorPlant' object: no camera, rig or light is touched.
/// Put this file in Assets/TurboTraining/Editor/
/// </summary>
public static class PlantBlockout
{
    [MenuItem("Training/B2 Build Plant Blockout")]
    public static void Build()
    {
        GameObject old = GameObject.Find("TurboCompressorPlant");
        if (old != null) Object.DestroyImmediate(old);

        GameObject root = new GameObject("TurboCompressorPlant");
        // 7 m in front of a rig standing at the origin and facing +Z; the control panel faces the rig.
        root.transform.position = new Vector3(0f, 0f, 7f);
        Color steel = new Color(0.55f, 0.60f, 0.65f);
        Color dark = new Color(0.12f, 0.14f, 0.17f);
        Color white = new Color(0.92f, 0.92f, 0.92f);

        // Equipment
        Part(root, PrimitiveType.Cube,     "Skid Base",          new Vector3(0f, 0.1f, 0f),     new Vector3(9f, 0.2f, 4.5f),      Vector3.zero,              new Color(0.30f, 0.32f, 0.35f));
        Part(root, PrimitiveType.Cylinder, "Compressor Casing",  new Vector3(1.6f, 1.2f, 0f),   new Vector3(1.6f, 1.4f, 1.6f),    new Vector3(0f, 0f, 90f),  steel);
        Part(root, PrimitiveType.Cylinder, "Driver Motor",       new Vector3(-2.4f, 1.1f, 0f),  new Vector3(1.3f, 1.2f, 1.3f),    new Vector3(0f, 0f, 90f),  new Color(0.20f, 0.40f, 0.70f));
        Part(root, PrimitiveType.Cylinder, "Main Line Pipe",     new Vector3(3.1f, 1.0f, -2f),  new Vector3(0.15f, 2.4f, 0.15f),  new Vector3(0f, 0f, 90f),  steel);
        Part(root, PrimitiveType.Cube,     "Control Panel",      new Vector3(-1.8f, 1.2f, -2.45f), new Vector3(4.6f, 1.9f, 0.2f), Vector3.zero,              dark);

        // Panel items (these become clickable in step B3)
        Part(root, PrimitiveType.Cylinder, "lube_oil_gauge",       new Vector3(-3.0f, 1.7f, -2.65f), new Vector3(0.5f, 0.05f, 0.5f), new Vector3(90f, 0f, 0f), white);
        Part(root, PrimitiveType.Cylinder, "lube_pressure_gauge",  new Vector3(-1.8f, 1.7f, -2.65f), new Vector3(0.5f, 0.05f, 0.5f), new Vector3(90f, 0f, 0f), white);
        Part(root, PrimitiveType.Cylinder, "aux_pump_button",      new Vector3(-0.8f, 1.3f, -2.65f), new Vector3(0.3f, 0.05f, 0.3f), new Vector3(90f, 0f, 0f), new Color(0.85f, 0.15f, 0.15f));
        Part(root, PrimitiveType.Cylinder, "driver_start_button",  new Vector3(-0.8f, 0.8f, -2.65f), new Vector3(0.3f, 0.05f, 0.3f), new Vector3(90f, 0f, 0f), new Color(0.15f, 0.70f, 0.25f));
        Part(root, PrimitiveType.Cube,     "vibration_panel",      new Vector3(-3.0f, 0.95f, -2.65f), new Vector3(0.9f, 0.55f, 0.08f), Vector3.zero,           new Color(0.05f, 0.10f, 0.12f));

        // Valves
        Part(root, PrimitiveType.Sphere, "seal_gas_valve",   new Vector3(0.9f, 1.0f, -2f), Vector3.one * 0.5f, Vector3.zero, new Color(0.20f, 0.45f, 0.95f));
        Part(root, PrimitiveType.Sphere, "suction_valve",    new Vector3(2.3f, 1.0f, -2f), Vector3.one * 0.5f, Vector3.zero, white);
        Part(root, PrimitiveType.Sphere, "discharge_valve",  new Vector3(3.9f, 1.0f, -2f), Vector3.one * 0.5f, Vector3.zero, white);
        Part(root, PrimitiveType.Sphere, "recycle_valve",    new Vector3(3.1f, 2.3f, -2f), Vector3.one * 0.5f, Vector3.zero, new Color(0.95f, 0.80f, 0.10f));

        Selection.activeGameObject = root;
        SceneView.lastActiveSceneView?.FrameSelected();
        Debug.Log("B2 done: plant blockout built under 'TurboCompressorPlant'. Save the scene with Ctrl+S.");
    }

    static void Part(GameObject root, PrimitiveType type, string name, Vector3 pos, Vector3 scale, Vector3 euler, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(root.transform, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.transform.localEulerAngles = euler;
        go.GetComponent<Renderer>().sharedMaterial = GetMaterial(color);
    }

    // One saved material per colour, copied from the default so it works in built-in, URP and HDRP.
    static Material GetMaterial(Color color)
    {
        if (!AssetDatabase.IsValidFolder("Assets/TurboTraining"))
            AssetDatabase.CreateFolder("Assets", "TurboTraining");
        if (!AssetDatabase.IsValidFolder("Assets/TurboTraining/Materials"))
            AssetDatabase.CreateFolder("Assets/TurboTraining", "Materials");

        string path = "Assets/TurboTraining/Materials/Mat_" + ColorUtility.ToHtmlStringRGB(color) + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material source = temp.GetComponent<Renderer>().sharedMaterial;
        Object.DestroyImmediate(temp);

        Material material = new Material(source);
        material.color = color;
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}