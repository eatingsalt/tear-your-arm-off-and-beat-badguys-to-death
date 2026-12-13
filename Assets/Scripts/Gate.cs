using UnityEngine;

public class Gate : MonoBehaviour
{

    [SerializeField] float openPos;

    [SerializeField] float closedPos;

    [SerializeField] Collider doorCol;
    [SerializeField] Transform door;


    public void openGate()
    {
        doorCol.enabled = false;
        door.localPosition = new Vector3(door.localPosition.x, Mathf.Lerp(door.localPosition.y, openPos, 0.1f), door.localPosition.z);
    }
    public void closeGate()
    {
        doorCol.enabled = true;
        door.localPosition = new Vector3(door.localPosition.x, Mathf.Lerp(door.localPosition.y, closedPos, 0.1f), door.localPosition.z);

    }

    
}
