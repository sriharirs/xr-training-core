using UnityEditor;
using UnityEngine;

/// <summary>Check for B8: opens the folder where session files are saved.</summary>
public static class OpenLogFolder
{
    [MenuItem("Training/B8 Open Log Folder")]
    public static void Open()
    {
        Debug.Log("Session logs folder: " + Application.persistentDataPath);
        EditorUtility.RevealInFinder(Application.persistentDataPath + "/");
    }
}
