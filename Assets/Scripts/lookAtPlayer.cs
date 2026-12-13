using UnityEngine;



public class lookAtPlayer : MonoBehaviour
{

    public Transform player;
    public Transform orientation;
    public Transform visualOrient;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        player = GameObject.Find("Body").transform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        

        orientation.LookAt(player);

        visualOrient.rotation = Quaternion.Euler(0, orientation.rotation.eulerAngles.y, 0);

    }
}
