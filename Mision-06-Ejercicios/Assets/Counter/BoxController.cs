using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BoxController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 14f;
    [SerializeField] private float moveLimit = 9f;

    private Vector3 startPos;
    private Vector3 rightDir;
    private float currentOffset;

    void Start()
    {
        startPos = transform.position;
        rightDir = Camera.main != null ? Camera.main.transform.right : Vector3.right;
        rightDir.y = 0f;
        rightDir.Normalize();
    }

    void Update()
    {
        float input = GetHorizontalInput();
        currentOffset = Mathf.Clamp(currentOffset + input * moveSpeed * Time.deltaTime, -moveLimit, moveLimit);
        transform.position = startPos + rightDir * currentOffset;
    }

    private float GetHorizontalInput()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            float val = 0f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) val += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) val -= 1f;
            return val;
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetAxis("Horizontal");
#else
        return 0f;
#endif
    }
}