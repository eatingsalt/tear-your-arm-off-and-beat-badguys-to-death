using UnityEngine;

public class projectile : MonoBehaviour
{
    Collider[] playerhit;

    bool go = false;
    Transform goDir;

    [SerializeField] Rigidbody rb;
    

    void FixedUpdate()
    {
        if (go)
        {
            rb.AddForce(goDir.forward * 40);
            playerhit = Physics.OverlapSphere(this.transform.position, 1.4f);
            foreach (Collider player in playerhit)
            {

                player.GetComponent<stats>()?.takeDamage(10);
                Destroy(gameObject);
            }
        }
       
    }

    public void dir(Transform forw)
    {
        go = true;
        goDir = forw;
    }
}
