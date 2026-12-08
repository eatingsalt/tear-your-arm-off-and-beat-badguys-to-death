using UnityEngine;
using UnityEngine.InputSystem;



public class firstPersonCam : MonoBehaviour
{
    public float sens = 100f;
    public Transform body;

    float xRot = 0f;

    Vector3 mouse;


    public InputSystem_Actions input;

    private InputAction look;

    void Awake()
    {
        input = new InputSystem_Actions();
    }

    void OnEnable()
    {
        look = input.Player.Look;
        look.Enable();
    }

    void OnDisable()
    {
        look.Disable();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        PlayerPrefs.SetFloat("currentSensitivity", sens );


        if (Cursor.lockState == CursorLockMode.Locked)
        {

            mouse = new Vector3(look.ReadValue<Vector2>().x * sens * Time.deltaTime, 0, look.ReadValue<Vector2>().y * sens * Time.deltaTime);

            xRot -= mouse.z;
            xRot = Mathf.Clamp(xRot, -90f, 90f);

            transform.localRotation = Quaternion.Euler(xRot, 0f, 0f);

            body.Rotate(Vector3.up * mouse.x);
        }
    }
}
