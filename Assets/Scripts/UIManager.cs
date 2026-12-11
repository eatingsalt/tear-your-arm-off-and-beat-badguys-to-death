using UnityEngine;
using UnityEngine.InputSystem;


public class UIManager : MonoBehaviour
{

    [SerializeField] private InputActionAsset iaa;


    private static InputActionMap player;
    private static InputActionMap ui;

    void Awake()
    {
        
        player = iaa.FindActionMap("Player");
        ui = iaa.FindActionMap("UI");
    }


    public static void OpenUI()
    {
        ui.Enable();
        player.Disable();

        

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public static void CloseUI()
    {
        ui.Disable();
        player.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


}
