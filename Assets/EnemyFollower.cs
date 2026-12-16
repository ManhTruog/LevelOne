using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyFollower : ManhMonoBehaviour
{
    [SerializeField] private EnemyCtrl _enemyCtrl;
    public EnemyCtrl EnemyCtrl => _enemyCtrl;

    [SerializeField] private GameObject _target;
    public GameObject Target => _target;

    [SerializeField] private float _speed = 1.5f;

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
        if (this._target == null) return;

        transform.root.position = Vector2.MoveTowards(
            transform.root.position,
            this._target.transform.position,
            this._speed * Time.fixedDeltaTime
            );

    }
}
