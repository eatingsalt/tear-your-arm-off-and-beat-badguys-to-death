using UnityEngine;
using TMPro;


public class organMan : MonoBehaviour, IInteract
{

    private int lineCount = 0;
    private const int lineAmt = 3;

    string[] lines = {
        "Cant win without making Sacrifices",
        "Ill make you a good offer",
        "Give me your flesh and ill give you power"
    };


    private bool offering = false;

    public string interactMessage => "Press E to talk";

    [SerializeField] TextMeshPro diaBox;


    void Update()
    {
        
    }

    void nextLine()
    {
        if(offering == true)
        {
            closeOffer();
        }
        if(lineCount != lineAmt)
        {
            diaBox.text = lines[lineCount];

            lineCount++;
        }
        else
        {
            offer();
            offering = true;
        }
    }

    void offer()
    {
        UIManager.OpenUI();


    }

    void closeOffer()
    {
        UIManager.CloseUI();
    }
    
    public void Interact()
    {
        nextLine();
    }
    
    
}
