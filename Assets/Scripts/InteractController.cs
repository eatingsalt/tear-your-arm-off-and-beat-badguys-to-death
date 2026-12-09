using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;


public class InteractController : MonoBehaviour
{

    [SerializeField] Camera cam;

    [SerializeField] TextMeshProUGUI tmp;

    [SerializeField] float interDist = 5f;

    public InputSystem_Actions input;

    private InputAction interacted;


    IInteract targetInter;

    public void Awake()
    {
        input = new InputSystem_Actions();
    }

    public void OnEnable()
    {
        interacted = input.Player.Interact;
        interacted.Enable();

        interacted.performed += interacty;
    }

    public void OnDisable()
    {
        interacted.performed -= interacty;
        interacted.Disable();
    }

    public void Update()
    {

        UpdateInter();
        UpdateInterText();
        CheckInterInput();

    }

    void UpdateInter()
    {
        Ray ray = cam.ViewportPointToRay(new Vector2(0.5f, 0.5f));

        Physics.Raycast(ray, out RaycastHit hit, interDist);

        targetInter = hit.collider?.GetComponent<IInteract>();


    }

    void UpdateInterText()
    {
        if(targetInter == null)
        {
            tmp.text = string.Empty;
        }
        else
        {
            tmp.text = targetInter.interactMessage;
        }
    }

    void CheckInterInput()
    {
        if (targetInter != null && (interacted.ReadValue<float>() == 1))
        {
            targetInter.Interact();
        }
    }

    public void interacty(InputAction.CallbackContext context)
    {
        if (targetInter != null)
        {
            targetInter.Interact();
        }  
    }




}
