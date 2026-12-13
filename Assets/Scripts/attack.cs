using UnityEngine;
using UnityEngine.InputSystem;


public class attack : MonoBehaviour
{
    public InputSystem_Actions input;

    private InputAction prim;
    private InputAction sec;

    [SerializeField] Animator anim;
    [SerializeField] AnimationEvents animE;

    bool handEquipped = false;
    //bool gunEquipped = false;


    public bool canAttack;


    [SerializeField] Weapon hand;

    public Weapon currentWeapon;

    void Awake()
    {
        input = new InputSystem_Actions();
        currentWeapon = hand;
        animE.weapon = currentWeapon;

    }

    void OnEnable()
    {
        prim = input.Player.Attack;
        prim.Enable();

        prim.performed += primaryAttack;

        sec = input.Player.AltAttack;
        sec.Enable();

        sec.performed += secAttack;

    }

    void OnDisable()
    {
        prim.Disable();
        sec.Disable();
    }


    void primaryAttack(InputAction.CallbackContext context)
    {
        if (canAttack)
        {
            currentWeapon.mainAtkStart();

        }
        return;
    }
    void secAttack(InputAction.CallbackContext context)
    {
        if (canAttack)
        {
            currentWeapon.secAtkStart();

        }
        return;
    }

    public void setCanAttack()
    {
       
        anim.SetBool("canAttack", canAttack);

    }

    public void FixedUpdate()
    {
        if((currentWeapon == hand) && (!handEquipped) )
        {
            handEquipped = true;
            //gunEquipped = false;
            anim.SetTrigger("Equip");
            animE.weapon = currentWeapon;
        }
        /*
        if((currentWeapon == gun) && (!gunEquipped)){
            gunEquipped = true;
            handEquipped = false;

            anim.SetTrigger("Equip");
        }*/
    }


}
