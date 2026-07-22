using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class ObjectRotate3D : MonoBehaviour
{
    public float rotateSpeed = 0.2f;

    private Vector2 lastPosition;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        RotateWithMouse();
        RotateWithTouch();
    }

    // PC
    void RotateWithMouse()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            lastPosition = Mouse.current.position.ReadValue();
        }

        if (Mouse.current.leftButton.isPressed)
        {
            RotateObject(Mouse.current.position.ReadValue());
        }
    }

    // Android
    void RotateWithTouch()
    {
        if (Touch.activeTouches.Count == 1)
        {
            var touch = Touch.activeTouches[0];

            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                lastPosition = touch.screenPosition;
            }

            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                RotateObject(touch.screenPosition);
            }
        }
    }

    void RotateObject(Vector2 currentPos)
    {
        Vector2 delta = currentPos - lastPosition;

        float rotX = delta.y * rotateSpeed;
        float rotY = -delta.x * rotateSpeed;

        transform.Rotate(Vector3.up, rotY, Space.World);
        transform.Rotate(Vector3.right, rotX, Space.World);

        lastPosition = currentPos;
    }
}