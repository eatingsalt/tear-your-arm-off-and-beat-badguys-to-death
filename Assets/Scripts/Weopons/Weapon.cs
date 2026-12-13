using UnityEngine;
using System.Collections;


public abstract class Weapon : MonoBehaviour
{



    public abstract void mainAtkStart();
    public abstract void secAtkStart();


    [SerializeField] protected Transform atkPoint;

    [SerializeField] protected LayerMask enemyLayer;

    [SerializeField] protected Animator anim;


    public bool attacking;
}
