using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : ManhMonoBehaviour
{
    [SerializeField] private EnemyCtrl _enemyCtrl;
    public EnemyCtrl EnemyCtrl => _enemyCtrl;

    protected override void LoadComponents()
    {
        this._enemyCtrl = transform.parent.GetComponent<EnemyCtrl>();
    }

    protected override void Start()
    {
        this.Spawn();
    }

    protected void Spawn()
    {
        EnemyCtrl.Rb.position = this.transform.position;
    }
    
}
