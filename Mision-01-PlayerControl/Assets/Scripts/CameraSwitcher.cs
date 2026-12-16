using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CameraSwitcher : MonoBehaviour
{
    public Camera camera1;
    public Camera camera2;
    private bool isCamera1Active = true;

    void Start()
    {
        camera1.enabled = true;
        camera2.enabled = false;
    }

    void Update()
    {
        if (PressedSwitchKey())
        {
            SwitchCameras();
        }
    }

    private bool PressedSwitchKey()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.C))
            return true;
#endif
        return false;
    }

    void SwitchCameras()
    {
        isCamera1Active = !isCamera1Active;
        camera1.enabled = isCamera1Active;
        camera2.enabled = !isCamera1Active;
    }
}