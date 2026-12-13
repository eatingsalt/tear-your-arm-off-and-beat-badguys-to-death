using UnityEngine;
using System.Collections;

public class Hand : Weapon
{

    float slapSize = 3f;
    float punchSize = 4.4f;
    float atkSize = 0f;

    [SerializeField] stats st;
    float dmgMult;
    float slapDmg;

    Collider[] enemiesHit;

    [SerializeField] Rigidbody rb;
    Rigidbody enemyRb;

    void Awake()
    {
        dmgMult = st.dmgMult;
        slapDmg = st.slapDmg;
    }


    public override void mainAtkStart()
    {
        StartCoroutine(mainAtk());
    }

    IEnumerator mainAtk()
    {
        anim.SetTrigger("Slap");

        atkSize = slapSize;

        while (!attacking)
        {
            yield return null;
        }



    }

    public override void secAtkStart()
    {
        StartCoroutine(secAtk());
    }

    IEnumerator secAtk()
    {
        anim.SetTrigger("Punch");

        atkSize = punchSize;

        while (!attacking)
        {
            yield return null;
        }

        if (attacking)
        {
            rb.AddForce(atkPoint.forward * 40, ForceMode.Impulse);

        }






    }

    void FixedUpdate()
    {
        if (attacking)
        {
            

            enemiesHit = Physics.OverlapSphere(atkPoint.position, atkSize, enemyLayer);
            foreach (Collider enemy in enemiesHit)
            {
                if(atkSize == slapSize)
                {
                    enemy.GetComponent<Enemy>().TakeDamage(25, atkPoint);
                    enemyRb = enemy.GetComponent<Rigidbody>();
                }
                else
                {
                    enemy.GetComponent<Enemy>().TakeDamage(40, atkPoint);
                    enemyRb = enemy.GetComponent<Rigidbody>();
                    enemyRb.AddForce(atkPoint.forward * 5, ForceMode.Impulse);
                }


            }

        }
    }




}
