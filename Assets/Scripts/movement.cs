using UnityEngine;
using UnityEngine.InputSystem;


public class movement : MonoBehaviour
{


    public float speed = 5f;
    public float jumpPower = 0.01f;

    public float gravity = 9.81f;

    bool grounded = false;

    public Transform groundCheck;
    public Transform lookDir;
    public Rigidbody rb;

    Vector2 friction = Vector2.zero;
    public float frictionRate = 5f;

    public LayerMask groundLayer;

    Vector3 moveDir = Vector3.zero;

    public InputSystem_Actions input;

    private InputAction move;
    private InputAction jump;
    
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
    }

    void OnDisable()
    {
        move.Disable();
        jump.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        grounded = Physics.CheckSphere(groundCheck.position, 0.1f, groundLayer);

        moveDir.x = move.ReadValue<Vector2>().x;
        moveDir.y = jump.ReadValue<float>();
        moveDir.z = move.ReadValue<Vector2>().y;
   


        
        rb.AddForce(moveDir.z * speed * lookDir.forward * Time.deltaTime, ForceMode.VelocityChange);
        rb.AddForce(moveDir.x * speed * lookDir.right * Time.deltaTime, ForceMode.VelocityChange);


        if (grounded)
        {

            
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


         
        }
        else
        {
            rb.AddForce(gravity * -lookDir.up, ForceMode.Acceleration);
        }



    }
}
