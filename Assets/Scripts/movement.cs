using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public class movement : MonoBehaviour
{

    [SerializeField] Animator anim;

    public float speed = 5f;
    float groundSpeed;
    float airSpeed;
    public float jumpPower = 0.0005f;
    public float slideMult = 1.8f;

    public float gravity = 9.81f;

    bool grounded = false;
    bool realGrounded = false;
    bool alreadyAir = false;

    public Transform groundCheck;
    public Transform lookDir;
    public Rigidbody rb;

    Vector2 friction = Vector2.zero;
    public float frictionRate = 5f;

    public LayerMask groundLayer;

    Vector3 moveDir = Vector3.zero;

    float sliding = 0f;
    Vector3 LDFSave;
    Vector3 LDRSave;
    float slid = 0f;
    float FIfor = 0f;
    float FIright = 0f;
    Vector3 realSlideDir = Vector3.zero;

    public InputSystem_Actions input;

    private InputAction move;
    private InputAction jump;
    private InputAction slide;

    [SerializeField] Transform mainBody;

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

        realGrounded = Physics.CheckSphere(groundCheck.position, 0.3f, groundLayer);

        if ((realGrounded) && (!alreadyAir)) {
            alreadyAir = true;
            StartCoroutine(coyoteTime());
            
        }
        

        moveDir.x = move.ReadValue<Vector2>().x;
        moveDir.y = jump.ReadValue<float>();
        moveDir.z = move.ReadValue<Vector2>().y;
        sliding = slide.ReadValue<float>();

        if ((moveDir.x == 0) && (moveDir.z == 0)){
            anim.SetBool("Moving", false);
        }
        else
        {
            anim.SetBool("Moving", true);

        }

        if (sliding == 0)
        {
            mainBody.localScale = new Vector3(1, 1, 1);

        }

        if (grounded) { 

            if (sliding == 0)
            {
         

                defMove();
                slid = 0;
            }
            else
            {


                if (slid == 0)
                {
                    LDFSave = lookDir.forward;
                    LDRSave = lookDir.right;
                    FIfor = moveDir.z;
                    FIright = moveDir.x;
                    slid = 1;
                }
                if (slid == 1)
                {


                    realSlideDir = ((LDFSave * FIfor) + (LDRSave * FIright)).normalized;
                    slid = 2;
                }

                mainBody.localScale = new Vector3(1, 0.5f, 1);
                rb.AddForce(speed * slideMult * realSlideDir * Time.deltaTime, ForceMode.VelocityChange);
                



            }
        }
        else
        {
            defMove();
            mainBody.localScale = new Vector3(1, 1, 1);
        }




        if (grounded)
        {
            speed = groundSpeed;

            if (moveDir.y != 0)
            {
                grounded = realGrounded;
            }
            rb.AddForce(moveDir.y * jumpPower * lookDir.up, ForceMode.Impulse);
            
     
            rb.linearDamping = 5f;
         
        }
        else
        {
            slid = 0;
            rb.AddForce(gravity * -Vector3.up * 2, ForceMode.Acceleration);
            rb.linearDamping = 0.8f;
            speed = airSpeed;
        }



    }

    public void defMove()
    {
        rb.AddForce(moveDir.z * speed * lookDir.forward * Time.deltaTime, ForceMode.VelocityChange);
        rb.AddForce(moveDir.x * speed * lookDir.right * Time.deltaTime, ForceMode.VelocityChange);
    }

    IEnumerator coyoteTime()
    {
        yield return new WaitForSeconds(0.01f);

        grounded = realGrounded;
        alreadyAir = false;
    }
}
