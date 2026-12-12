using UnityEngine;
using System.Collections;


public abstract class Enemy : MonoBehaviour
{

    
    protected float hp;
    protected Rigidbody rb;
    protected Collider col;
    
    
    public void TakeDamage(float damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            StartCoroutine(Die());
        }
    }

    IEnumerator Die()
    {
        rb.freezeRotation = false;
        rb.AddForce(Vector3.up * 2, ForceMode.Impulse);
        yield return new WaitForSeconds(3f);
        this.col.enabled = false;
        gameObject.SetActive(false);
    }
}
