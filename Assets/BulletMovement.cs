using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletMovement : ManhMonoBehaviour
{
    [SerializeField] private BulletCtrl _bulletCtrl;
    public BulletCtrl BulletCtrl => _bulletCtrl;

    [SerializeField] private Vector2 _velocity;
    public Vector2 Velocity => _velocity;

    [SerializeField] private float _speed = 10f;

    protected override void LoadComponents()
    {
        this._bulletCtrl = transform.parent.GetComponent<BulletCtrl>();
    }

    public void BulletActive(Vector2 direction)
    {
        this._velocity = direction * this._speed;
        this._bulletCtrl.Rb2d.velocity = this._velocity;


    }



}
