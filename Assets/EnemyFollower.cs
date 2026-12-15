using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFollower : ManhMonoBehaviour
{
    [SerializeField] private EnemyCtrl _enemyCtrl;
    public EnemyCtrl EnemyCtrl => _enemyCtrl;

    [SerializeField] private GameObject _target;
    public GameObject Target => _target;

    protected override void LoadComponents()
    {
        this._enemyCtrl = transform.parent.GetComponent<EnemyCtrl>();
    }

    protected override void FixedUpdate()
    {
        this.FollowTarget();
    }

    public void SetTarget(GameObject target)
    {
        this._target = target;
    }

    public virtual void FollowTarget()
    {
        transform.position = Vector2.MoveTowards(
            this._enemyCtrl.EnemySpawner.transform.position,
            this._target.transform.position,
            Time.fixedDeltaTime
            );
    }
}
