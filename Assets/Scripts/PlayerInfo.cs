using UnityEngine;

public class PlayerInfo : MonoBehaviour
{

    public static float hp;
    public static float dmgMult;
    public static float slapdamage;
    public static float punchdamage;


    public static float speed;

    private static bool dataObtained = false;

    private movement PlayerMove;
    private stats PlayerStats;

    void Awake()
    {
        
        hp = 100;
        dmgMult = 1;
        speed = 80;
        slapdamage = 25;
        punchdamage = 40;
    }

    void Start()
    {
        getPlayer();
        updatePlayer();

    }

    public void getPlayer()
    {
        if(!dataObtained)
        {
            dataObtained = true;
            PlayerMove = GameObject.Find("Body").GetComponent<movement>();
            PlayerStats = GameObject.Find("Body").GetComponent<stats>();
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
        PlayerStats.UpdateData(hp, dmgMult, slapdamage, punchdamage);
    }
    
    

    
                
}
