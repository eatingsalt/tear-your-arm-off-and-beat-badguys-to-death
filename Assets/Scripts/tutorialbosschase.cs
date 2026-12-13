using UnityEngine;

public class tutorialbosschase : MonoBehaviour
{
    [SerializeField] GameObject boss;
    void Awake()
    {
        boss.SetActive(false);


    }

    public void OnTriggerEnter(Collider player)
    {
        boss.SetActive(true);
    }
}
