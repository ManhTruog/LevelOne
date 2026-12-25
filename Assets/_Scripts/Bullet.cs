using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : ManhMonoBehaviour
{
    [SerializeField] private float _speed;
    public float Speed => _speed;

    [SerializeField] private int _damage;
    public int Damage => _damage;

    [SerializeField] private bool _isShoot;
    public bool IsShoot => _isShoot;

    public void ResetData()
    { 
        this._speed = 0;
        this._damage = 0;
        this._isShoot = false;
    }

    public bool IsShooting()
    {
        return this._isShoot = true;
    }
}
