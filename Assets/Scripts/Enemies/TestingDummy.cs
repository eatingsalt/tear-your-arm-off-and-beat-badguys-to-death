using UnityEngine;
using System.Collections;

public class TestingDummy : Enemy
{
    [SerializeField] float health;
    [SerializeField] Rigidbody _rb;
    [SerializeField] Collider _col;

    void Start()
    {
        hp = health;
        rb = _rb;
        col = _col;
    }


}
