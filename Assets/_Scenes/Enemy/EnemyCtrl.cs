using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyCtrl : ManhMonoBehaviour
{
    [SerializeField] private EnemySpawner _enemySpawner;
    public EnemySpawner EnemySpawner => _enemySpawner;

    //[SerializeField] private EnemyMovement _enemyMovement;
    //public EnemyMovement EnemyMovement => _enemyMovement;

    [SerializeField] private Rigidbody2D _rb;
    public Rigidbody2D Rb => _rb;

    protected override void LoadComponents()
    {
        this._enemySpawner = GetComponentInChildren<EnemySpawner>();
        //this._enemyMovement = GetComponentInChildren<PlayerMovement>();
        this._rb = GetComponent<Rigidbody2D>();
    }
}
