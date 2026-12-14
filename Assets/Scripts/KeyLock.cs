using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class KeyLock : MonoBehaviour
{
    public XRSocketInteractor socket;
    public DoorController door;

    void OnEnable() => socket.selectEntered.AddListener(OnInserted);
    void OnDisable() => socket.selectEntered.RemoveListener(OnInserted);

    void OnInserted(SelectEnterEventArgs args)
    {
        Debug.Log("Inserted: " + args.interactableObject.transform.name);
        if (args.interactableObject.transform.CompareTag("Key"))
            door.Open();
    }
}
