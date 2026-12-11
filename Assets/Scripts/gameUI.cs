using UnityEngine;
using TMPro;

public class gameUI : MonoBehaviour
{
    [SerializeField] TMP_Text hpText;
    [SerializeField] stats playerStats;

    public void Update()
    {
        hpText.text = "HP: " + playerStats.hp;
    }
}
