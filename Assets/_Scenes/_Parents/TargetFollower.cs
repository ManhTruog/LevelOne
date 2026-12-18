using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetFollower : ManhMonoBehaviour
{
    [Header("Target Follower")]
    [SerializeField] private GameObject _target;
    public GameObject Target => _target;

    [SerializeField] private float _speed = 2f;
    public float Speed => _speed;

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
