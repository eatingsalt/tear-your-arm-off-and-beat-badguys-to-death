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

    private bool interacting = false;

    public string interactMessage => "Press E to talk";

    [SerializeField] TextMeshPro diaBox;


    void Update()
    {
        if (!interacting)
        {
            lineCount = 0;
        }
    }

    void nextLine()
    {
        if(lineCount != lineAmt)
        {
            diaBox.text = lines[lineCount];

            lineCount++;
        }
        else
        {
            offers();
        }
    }

    void offers()
    {
        Debug.Log("offering");
    }
    
    public void Interact()
    {
        interacting = true;
        nextLine();
    }
    
}
