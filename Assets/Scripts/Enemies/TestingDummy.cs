using UnityEngine;
using System.Collections;

public class TestingDummy : Enemy
{

    Collider[] playerhit;

    bool hitPlayer;

    float cdTime = 10f;

    void Start()
    {

        canAttack = true;
    }

    void FixedUpdate()
    {
        if (canAttack) 
        {
            hitPlayer = Physics.CheckSphere(this.transform.position, 6f, playerLayer);

        }

        if (hitPlayer)
        {
            Debug.Log("Player in range");
            playerhit = Physics.OverlapSphere(atkPoint.position, 3f, playerLayer);
            foreach (Collider player in playerhit)
            {

                canAttack = false;
                hitPlayer = false;
                player.GetComponent<stats>().takeDamage(10);
                Debug.Log("Player hit");
                StartCoroutine(attackCD());


            }
        }
        

    }

    IEnumerator attackCD()
    {
        yield return new WaitForSeconds(cdTime);
        canAttack = true;
    }



}
