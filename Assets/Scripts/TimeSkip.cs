using UnityEngine;
using UnityEngine.InputSystem;

public class TimeSkip : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.isPressed) Time.timeScale = 1;

        if (Keyboard.current.wKey.wasPressedThisFrame) Time.timeScale++;
        else if (Keyboard.current.sKey.wasPressedThisFrame) Time.timeScale--;
    }
}
