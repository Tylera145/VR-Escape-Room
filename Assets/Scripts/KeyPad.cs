using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Keypad : MonoBehaviour
{
    public TMP_Text display;
    public string correctCode = "2280";
    public UnityEvent onCorrect;

    string entered = "";
    bool locked;

    void Start() => Refresh();

    public void AddDigit(string digit)
    {
        if (locked || entered.Length >= correctCode.Length) return;
        entered += digit;
        Refresh();
        if (entered.Length == correctCode.Length) Check();
    }

    public void Clear()
    {
        if (locked) return;
        entered = "";
        Refresh();
    }

    void Check()
    {
        if (entered == correctCode)
        {
            locked = true;
            display.color = Color.green;
            display.text = "OPEN";
            onCorrect.Invoke();
        }
        else
        {
            StartCoroutine(Wrong());
        }
    }

    IEnumerator Wrong()
    {
        locked = true;
        display.color = Color.red;
        display.text = "WRONG";
        yield return new WaitForSeconds(1f);
        entered = "";
        display.color = Color.white;
        locked = false;
        Refresh();
    }

    void Refresh()
    {
        display.text = entered + new string('_', correctCode.Length - entered.Length);
    }
}
