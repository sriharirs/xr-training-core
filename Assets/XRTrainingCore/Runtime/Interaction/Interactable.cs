using System;
using UnityEngine;
using UnityEngine.Events;

namespace XRTrainingCore
{
    /// <summary>
    /// Raises an event when selected (trigger in VR, left click on desktop).
    /// B3: adds an id and a static OnActivated(id) event, so training logic can listen without references.
    /// Existing objects with an empty id behave exactly as before.
    /// </summary>
    public class Interactable : MonoBehaviour
    {
        public static event Action<string> OnActivated;

        [SerializeField] string id;
        [SerializeField] string displayName;
        public UnityEvent onSelected;

        public string Id => id;
        public string DisplayName => string.IsNullOrEmpty(displayName) ? id : displayName;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { OnActivated = null; }

        public void Select()
        {
            onSelected?.Invoke();
            if (!string.IsNullOrEmpty(id))
            {
                Debug.Log("[Interactable] " + id);
                OnActivated?.Invoke(id);
            }
        }
    }
}