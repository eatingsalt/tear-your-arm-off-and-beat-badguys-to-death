using UnityEngine;

public class findplayer : MonoBehaviour
{
    [SerializeField] lookAtPlayer lookat;

    void Awake()
    {
        lookat.player = GameObject.Find("Body").transform;
    }
}
