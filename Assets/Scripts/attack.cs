using UnityEngine;
using UnityEngine.InputSystem;


public class attack : MonoBehaviour
{
    public InputSystem_Actions input;

    private InputAction prim;


    [SerializeField] Weapon hand;

    private Weapon currentWeapon;

    void Awake()
    {
        input = new InputSystem_Actions();
    }

    void OnEnable()
    {
        prim = input.Player.Attack;
        prim.Enable();

        prim.performed += primaryAttack;

    }

    void OnDisable()
    {
        prim.Disable();
    }

    void Update()
    {
        currentWeapon = hand;
    }


    void primaryAttack(InputAction.CallbackContext context)
    {
        currentWeapon.mainAtkStart();
    }
}
