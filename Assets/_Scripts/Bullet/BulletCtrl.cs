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


    protected override void LoadComponents()
    {
        this._bulletPrefab = GameObject.FindWithTag("Bullet");
        this._bulletSpawner = GameObject.FindAnyObjectByType<BulletSpawner>();
        this._bulletPool = GameObject.FindAnyObjectByType<BulletPool>();
        this._playerCtrl = GameObject.FindAnyObjectByType<PlayerCtrl>();
    }
}
