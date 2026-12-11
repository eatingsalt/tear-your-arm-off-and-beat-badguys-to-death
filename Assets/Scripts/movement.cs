using UnityEngine;
using UnityEngine.InputSystem;


public class movement : MonoBehaviour
{


    public float speed = 5f;
    float groundSpeed;
    float airSpeed;
    public float jumpPower = 0.01f;
    public float slideMult = 1.8f;

    public float gravity = 9.81f;

    bool grounded = false;

    public Transform groundCheck;
    public Transform lookDir;
    public Rigidbody rb;

    Vector2 friction = Vector2.zero;
    public float frictionRate = 5f;

    public LayerMask groundLayer;

    Vector3 moveDir = Vector3.zero;

    float sliding = 0f;
    Vector3 LDSave;
    float slid = 0f;

    public InputSystem_Actions input;

    private InputAction move;
    private InputAction jump;
    private InputAction slide;
    
    void Awake()
    {
        input = new InputSystem_Actions();
    }

    void OnEnable()
    {
        move = input.Player.Move;
        move.Enable();

        jump = input.Player.Jump;
        jump.Enable();

        slide = input.Player.Slide;
        slide.Enable();
    }

    void OnDisable()
    {
        move.Disable();
        jump.Disable();
        slide.Disable();
    }

    public void UpdateData(float newSpeed)
    {
        speed = newSpeed;
        airSpeed = speed * 0.35f;
        groundSpeed = speed;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        airSpeed = speed * 0.35f;
        groundSpeed = speed;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        grounded = Physics.CheckSphere(groundCheck.position, 0.1f, groundLayer);

        moveDir.x = move.ReadValue<Vector2>().x;
        moveDir.y = jump.ReadValue<float>();
        moveDir.z = move.ReadValue<Vector2>().y;
        sliding = slide.ReadValue<float>();

        if (sliding == 0) {
            rb.AddForce(moveDir.z * speed * lookDir.forward * Time.deltaTime, ForceMode.VelocityChange);
            rb.AddForce(moveDir.x * speed * lookDir.right * Time.deltaTime, ForceMode.VelocityChange);
            slid = 0;
        }
        else
        {
            if (slid == 0)
            {
                LDSave = lookDir.forward;
                slid = 1;
            }
            rb.AddForce(speed * slideMult * LDSave * Time.deltaTime, ForceMode.VelocityChange);

        } 



        if (grounded)
        {
            speed = groundSpeed;

            rb.AddForce(moveDir.y * jumpPower * lookDir.up, ForceMode.Impulse);

            



            /*
            if(moveDir.z == 0 && moveDir.x == 0)
            {
                friction.x = Mathf.Lerp(rb.linearVelocity.x * lookDir.right.magnitude, 0, frictionRate * Time.deltaTime);
                friction.y = Mathf.Lerp(rb.linearVelocity.z * lookDir.forward.magnitude, 0, frictionRate * Time.deltaTime);
                //rb.linearVelocity = new Vector3(friction.x, rb.linearVelocity.y, friction.y);
                rb.AddForce(friction.y * -lookDir.forward * Time.deltaTime, ForceMode.VelocityChange);
                rb.AddForce(friction.x * -lookDir.right * Time.deltaTime, ForceMode.VelocityChange);
            }*/

            rb.linearDamping = 5f;
         
        }
        else
        {
            rb.AddForce(gravity * -lookDir.up, ForceMode.Acceleration);
            rb.linearDamping = 0.8f;
            speed = airSpeed;
        }



    }
}
