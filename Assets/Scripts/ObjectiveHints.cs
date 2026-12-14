using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ObjectiveHints : MonoBehaviour
{
    public TMP_Text label;
    public XRGrabInteractable key;
    public XRSocketInteractor socket;
    public Renderer lockLight;

    void Start()
    {
        label.text = "Find the key on the table";
        if (lockLight) lockLight.material.color = Color.red;
        key.selectEntered.AddListener(_ => label.text = "Take the key to the lock.");
        socket.selectEntered.AddListener(_ =>
        {
            label.text = "The door is open, Find the Code to the next room!";
            if (lockLight) lockLight.material.color = Color.green;
        });
    }
}