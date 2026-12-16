using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : ManhMonoBehaviour
{
    [SerializeField] private EnemyCtrl _enemyCtrl;
    public EnemyCtrl EnemyCtrl => _enemyCtrl;

    protected override void LoadComponents()
    {
        this._enemyCtrl = GameObject.FindAnyObjectByType<EnemyCtrl>();
    }

    protected override void Start()
    {
        this.Spawn();
    }

    protected void Spawn()
    {
        GameObject enemy = Instantiate(this._enemyCtrl.EnemyPrefab, this.transform.position, Quaternion.identity);
        this._enemyCtrl.EnemyPrefab.SetActive(false);
        
        EnemyFollower enemyFollower = enemy.GetComponentInChildren<EnemyFollower>();
        if (enemyFollower == null) return;
        enemyFollower.SetTarget(this._enemyCtrl.PlayerCtrl.PlayerPrefab);
        

    }

    


    
}
