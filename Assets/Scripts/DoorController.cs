using System.Collections;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public GameObject endPanel;
    public float openAngle = 90f;
    public float duration = 1.5f;
    bool opened;

    public void Open()
    {
        Debug.Log("Door.Open called on " + gameObject.name);
        if (opened) return;
        opened = true;
        StartCoroutine(Swing());
    }

    IEnumerator Swing()
    {
        Quaternion start = transform.rotation;
        Quaternion end = start * Quaternion.Euler(0, openAngle, 0);
        for (float t = 0; t < 1; t += Time.deltaTime / duration)
        {
            transform.rotation = Quaternion.Slerp(start, end, t);
            yield return null;
        }
        transform.rotation = end;
        if (endPanel) endPanel.SetActive(true);
    }
}