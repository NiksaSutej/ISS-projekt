using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public class MissileLauncher : MonoBehaviour
{
    public int aimType = -1;

    public Transform automaticCamPos;
    public Transform manualcameraPos;
    public Transform camera;

    public float sensitivity = 2f;
    float ySmjer;
    float xSmjer;

    private void Start()
    {
        Manual();
    }

    public void Automatic()
    {
        Cursor.lockState = CursorLockMode.Confined;
        aimType = 1;
        camera.parent = automaticCamPos;
        Resetcamera();
    }

    public void Manual()
    {
        Cursor.lockState = CursorLockMode.Locked;
        aimType = 0;
        camera.parent = manualcameraPos;
        Resetcamera();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            if (aimType == 0) Automatic();
            else Manual();
        if (aimType == 0)
        {
            Vector2 mouse = Mouse.current.delta.ReadValue() * sensitivity;

            xSmjer = Mathf.Clamp(xSmjer + mouse.x, -45f, 45f);
            ySmjer = Mathf.Clamp(ySmjer - mouse.y, -45f, 15f);

            transform.rotation = Quaternion.Euler(ySmjer, xSmjer, 0f);
        }
        else
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit))
                transform.LookAt(hit.point);
        }
    }

    void Resetcamera()
    {
        camera.localPosition = Vector3.zero;
        camera.localRotation = Quaternion.identity;
        camera.localScale = Vector3.one;
    }
}
