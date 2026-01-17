using System;
using UnityEngine;

/// <summary>
/// Class responsible for capturing player input and raising corresponding events.
/// </summary>
public class PlayerInput : MonoBehaviour
{
    public event Action onAplha1Pressed;
    public event Action onAplha2Pressed;
    public event Action onAplha3Pressed;
    public event Action onMouse0Pressed;
    public event Action onReloadActionPressed;
    public event Action onDropActionPressed;
    public event Action<float, float> onMovementInput;

    private void Update()
    {
        float rawX = Input.GetAxisRaw("Horizontal");
        float rawZ = Input.GetAxisRaw("Vertical");

        onMovementInput?.Invoke(rawX, rawZ);

        if (Input.GetKeyDown(KeyCode.Alpha1))
            onAplha1Pressed?.Invoke(); 

        if (Input.GetKeyDown(KeyCode.Alpha2))
            onAplha2Pressed?.Invoke();

        if (Input.GetKeyDown(KeyCode.Alpha3))
            onAplha3Pressed?.Invoke();

        if (Input.GetMouseButton(0))
            onMouse0Pressed?.Invoke();

        if (Input.GetKeyDown(KeyCode.R))
            onReloadActionPressed?.Invoke();

        if (Input.GetKeyDown(KeyCode.G))
            onDropActionPressed?.Invoke();
    }
}
