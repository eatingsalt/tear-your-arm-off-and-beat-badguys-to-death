using UnityEngine;
using System.Collections;
public class zardy : Enemy
{


    Collider[] playerhit;

    bool hitPlayer;

    float cdTime = 6;

    [SerializeField] GameObject projectilePrefab;
    GameObject projectile;

    void Start()
    {

        canAttack = true;
    }

    void FixedUpdate()
    {



        if (canAttack)
        {
            hitPlayer = Physics.CheckSphere(this.transform.position, 16f, playerLayer);
        }

        if (hitPlayer)
        {
            if (canAttack)
            {
                anim.SetTrigger("Attack");
                backanim.SetTrigger("Attack");

                canAttack = false;
                projectile = Instantiate(projectilePrefab, atkPoint.position, atkPoint.rotation);
                projectile.GetComponent<projectile>().dir(orient);

                look.enabled = false;

                attackCD();
            }
        }
        else
        {
            if (look.enabled == true)
            {
                rb.AddForce(orient.forward * 1);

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

    

