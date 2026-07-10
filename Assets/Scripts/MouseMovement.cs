using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    [SerializeField] private Transform playerBody;
    [SerializeField] private Transform cameraBody;

    [SerializeField] private float mouseSensitivity = 40f;

    private float xRotation = 0f;
    private float yRotation = 0f;

    private float mouseX;
    private float mouseY;


    void Start()
    {
        LockCursor();
    }


    void Update()
    {
        HandleInput();
        HandleRotation();
    }

    private void HandleInput()
    {
        mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * 5f * Time.deltaTime;
        mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * 5f * Time.deltaTime;
    }

    private void HandleRotation()
    {
        //control rotation around x axis (Look up and down)
        xRotation -= mouseY;

        //we clamp the rotation so we cant Over-rotate (like in real life)
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //control rotation around y axis (Look up and down)
        yRotation += mouseX;

        //applying both rotations
        playerBody.rotation = Quaternion.Euler(0f, yRotation, 0f);
        cameraBody.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
    

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

}