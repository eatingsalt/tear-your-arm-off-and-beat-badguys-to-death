using UnityEngine;

public class stats : MonoBehaviour
{

    public float hp;

    public float dmgMult;



    public void UpdateData(float newHP, float newDmgMult)
    {
        hp = newHP;
        dmgMult = newDmgMult;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
