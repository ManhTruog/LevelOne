using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHP : ManhMonoBehaviour
{
    [SerializeField] private EnemyCtrl _enemyCtrl;
    public EnemyCtrl EnemyCtrl => _enemyCtrl;

    protected override void LoadComponents()
    {
        this._enemyCtrl = transform.parent.GetComponent<EnemyCtrl>();
    }
}
