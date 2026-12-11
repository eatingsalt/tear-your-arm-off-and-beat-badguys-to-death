using UnityEngine;

public class PlayerInfo : MonoBehaviour
{

    public static float hp;
    public static float dmgMult;


    public static float speed;

    private static bool dataObtained = false;

    private movement PlayerMove;
    private stats PlayerStats;

    public void getPlayer()
    {
        if(!dataObtained)
        {
            dataObtained = true;
            PlayerMove = GameObject.Find("Player").GetComponent<movement>();
            PlayerStats = GameObject.Find("Player").GetComponent<stats>();
        }
        if(PlayerMove != null || PlayerStats != null)
        {
            dataObtained = false;
        }

    }

    public void updateHP(float newHP)
    {
        hp = newHP;
        updatePlayer();
    }

    private void updatePlayer()
    {
        PlayerMove.UpdateData(speed);
        PlayerStats.UpdateData(hp, dmgMult);
    }
    
    

    
                
}
