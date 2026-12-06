using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using XRTrainingCore;

/// <summary>
/// Desktop backup for clicking: press F or Enter to select whatever is under the screen-centre dot.
/// (E is already "grab" in DesktopInputProvider, so it is not used here.)
/// Uses the same AimRay as SimpleInteractor. Put on the DesktopRig, next to SimpleInteractor.
/// Logs what it hits so problems are easy to see in the Console.
/// </summary>
public class KeyboardSelect : MonoBehaviour
{
    [SerializeField] float maxDistance = 8f;
    [SerializeField] bool showCrosshair = true;
    IInputProvider input;

    void Awake()
    {
        input = GetComponentInParent<IInputProvider>();
        if (input == null) Debug.LogWarning("[KeyboardSelect] No IInputProvider found on this object or its parents.");
    }

    void Update()
    {
        if (input == null || !KeyPressed()) return;

        RaycastHit hit;
        if (!Physics.Raycast(input.AimRay, out hit, maxDistance))
        {
            Debug.Log("[KeyboardSelect] Key pressed, ray hit nothing within " + maxDistance + " m. Move closer or aim at an object.");
            return;
        }

        Interactable item = hit.collider.GetComponentInParent<Interactable>();
        Debug.Log("[KeyboardSelect] Ray hit '" + hit.collider.name + "' at " + hit.distance.ToString("F1") + " m. Interactable: " +
                  (item == null ? "none (run Training > B3 Attach Interactables)" : "id='" + item.Id + "'"));
        if (item != null) item.Select();
    }

    void OnGUI()
    {
        if (!showCrosshair) return;
        float x = Screen.width * 0.5f, y = Screen.height * 0.5f;
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(x - 5f, y - 1f, 10f, 3f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x - 1f, y - 5f, 3f, 10f), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(x - 4f, y, 8f, 1f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x, y - 4f, 1f, 8f), Texture2D.whiteTexture);
    }

    static bool KeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        return k != null && (k.fKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Return);
#endif
    }
}