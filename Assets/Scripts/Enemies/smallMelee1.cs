using UnityEngine;
using System.Collections;

public class smallMelee : Enemy
{
    Collider[] playerhit;

    bool hitPlayer;

    float cdTime = 4;

    void Start()
    {

        canAttack = true;
    }

    void FixedUpdate()
    {

        
        
        if (canAttack)
        {
            hitPlayer = Physics.CheckSphere(this.transform.position, 4.8f, playerLayer);
        }

        if (hitPlayer)
        {
            if (canAttack)
            {
                anim.SetTrigger("Attack");
                backanim.SetTrigger("Attack");


                Debug.Log("Player in range");
                look.enabled = false;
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
        else
        {
            if(look.enabled == true)
            {
                rb.AddForce(orient.forward * 20);

            }
        }


    }

    IEnumerator attackCD()
    {
        yield return new WaitForSeconds(cdTime);
        canAttack = true;
        look.enabled = true;

    }
}
