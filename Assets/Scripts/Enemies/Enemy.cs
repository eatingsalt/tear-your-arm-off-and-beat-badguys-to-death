using UnityEngine;
using System.Collections;


public abstract class Enemy : MonoBehaviour
{


    [SerializeField] protected float hp;
    [SerializeField] protected Rigidbody rb;
    [SerializeField] protected Collider col;

    [SerializeField] protected lookAtPlayer look;

    protected bool canAttack;

    [SerializeField] protected Transform atkPoint;
    [SerializeField] protected LayerMask playerLayer;

    [SerializeField] protected Animator anim;
    [SerializeField] protected Animator backanim;

    [SerializeField] protected Transform orient;





    public void TakeDamage(float damage, Transform atkDir)
    {
        hp -= damage;
        rb.AddForce(atkDir.forward * 2, ForceMode.Impulse);
        if (hp <= 0)
        {
            rb.AddForce(atkDir.forward * 2, ForceMode.Impulse);

            StartCoroutine(Die());
        }
        

    }

    IEnumerator Die()
    {
        rb.freezeRotation = false;
        look.enabled = false;
        rb.AddExplosionForce(15, this.transform.localPosition, 0.01f, 20, ForceMode.Impulse);
        yield return new WaitForSeconds(3f);
        this.col.enabled = false;
        transform.parent.GetComponent<Room>().minusEnemy();
        gameObject.SetActive(false);
    }

    
}
