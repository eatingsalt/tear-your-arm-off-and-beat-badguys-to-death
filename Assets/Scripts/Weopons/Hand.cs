using UnityEngine;
using System.Collections;

public class Hand : Weapon
{


    [SerializeField] Transform atkPoint;

    [SerializeField] LayerMask enemyLayer;


    public override void mainAtkStart()
    {
        StartCoroutine(mainAtk());
    }

    IEnumerator mainAtk()
    {
        Debug.Log("starting");
        yield return new WaitForSeconds(0.1f);

        Collider[] enemiesHit = Physics.OverlapSphere(atkPoint.position, 3f, enemyLayer);

        foreach (Collider enemy in enemiesHit)
        {
            Debug.Log("hit enemy");
            enemy.GetComponent<Enemy>().TakeDamage(25);
            Rigidbody enemyRb = enemy.GetComponent<Rigidbody>();
            //enemyRb.AddForce(orientation.transform.forward * 10, ForceMode.Impulse);


        }

        Debug.Log("ending");
    }


}
