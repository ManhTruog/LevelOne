using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletCtrl : ManhMonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    public GameObject BulletPrefab => _bulletPrefab;

    [SerializeField] private BulletSpawner _bulletSpawner;
    public BulletSpawner BulletSpawner => _bulletSpawner;

    [SerializeField] private BulletPool _bulletPool;
    public BulletPool BulletPool => _bulletPool;

    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    [SerializeField] private Bullet _bullet;
    public Bullet Bullet => _bullet;

    [SerializeField] private Rigidbody2D _rb2d;
    public Rigidbody2D Rb2d => _rb2d;


    protected override void LoadComponents()
    {
        this._bulletPrefab = GameObject.FindWithTag("Bullet");
        this._bulletSpawner = GameObject.FindAnyObjectByType<BulletSpawner>();
        this._bulletPool = GameObject.FindAnyObjectByType<BulletPool>();
        this._playerCtrl = GameObject.FindAnyObjectByType<PlayerCtrl>();
        this._bullet = transform.root.GetComponent<Bullet>();
        this._rb2d = transform.root.GetComponent<Rigidbody2D>();
        this._rb2d.gravityScale = 0;
    }
}
