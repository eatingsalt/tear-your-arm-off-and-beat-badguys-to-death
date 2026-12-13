using UnityEngine;

public class exitRoom : MonoBehaviour
{
    [SerializeField] GameObject door;
    [SerializeField] Collider doorCol;
    [SerializeField] LayerMask playerLayer;
    [SerializeField] float lockedPosY;
    [SerializeField] Transform checkspot;
    [SerializeField] endgame endgam;


    bool playerHit;

    void Start()
    {
        doorCol.enabled = false;

    }

    void FixedUpdate()
    {
        playerHit = Physics.CheckSphere(checkspot.position, 1f, playerLayer);

        if (playerHit)
        {
            doorCol.enabled = true;
            door.transform.position = new Vector3(door.transform.position.x, Mathf.Lerp(door.transform.position.y, lockedPosY, 0.2f), door.transform.position.z);
            endgam.end();
        }
    }
}
