using UnityEngine;

public class stats : MonoBehaviour
{

    public float hp;
    public float maxhp;

    public float dmgMult;
    public float slapDmg;
    public float punchDmg;

    [SerializeField] Transform checkPoint;

    [SerializeField] Room[] rooms;

    public void UpdateData(float newHP, float newDmgMult, float newSlapDmg, float newPunchDmg)
    {
        hp = newHP;
        maxhp = newHP;
        dmgMult = newDmgMult;
        slapDmg = newSlapDmg;
        punchDmg = newPunchDmg;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void takeDamage(float damage)
    {
        hp -= damage;
        if (hp < 0)
        {
            Die();
        }

    }

    void Die()
    {
        Debug.Log("Died");
        hp = maxhp;
        transform.position = checkPoint.position;
        foreach(Room room in rooms)
        {
            room.cleared = false;
            room.playerEntered = false;
        }
    }
}