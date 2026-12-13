using UnityEngine;

public class Room : MonoBehaviour
{
    public int totalEnemyAmount;
    public int remainingEnemyAmount;
    public bool playerEntered;
    public bool enemiesSpawned;
    public bool cleared;

    [SerializeField] Collider roomArea;
    [SerializeField] Gate[] gates;
    [SerializeField] GameObject[] enemies;

    void Awake()
    {
        totalEnemyAmount = 0;
        
    }

    public void OnTriggerEnter(Collider player)
    {
        if (player.CompareTag("Player"))
        {
            
            playerEntered = true;
            spawnEnemies();
            foreach(Gate gat in gates)
            {
                gat.closeGate();
            }
        }
    }

    public void spawnEnemies()
    {
        foreach(GameObject enemy in enemies)
        {
            enemy.GetComponent<lookAtPlayer>().enabled = true;
            totalEnemyAmount++;
            remainingEnemyAmount++;
        }
    }

    public void FixedUpdate()
    {



        if (cleared)
        {
            foreach (Gate gat in gates)
            {
                gat.openGate();
            }
        }
        else
        {
            if (playerEntered)
            {
                foreach (Gate gat in gates)
                {
                    gat.closeGate();
                }
            }
            else
            {
                foreach (Gate gat in gates)
                {
                    gat.openGate();
                }

            }
        }
    }

    public void minusEnemy()
    {
        remainingEnemyAmount--;
        if(remainingEnemyAmount <= 0)
        {
            cleared = true;
        }
    }



}
