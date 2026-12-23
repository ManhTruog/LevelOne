using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletSpawner : ManhMonoBehaviour
{
    [SerializeField] private BulletCtrl _bulletCtrl;
    public BulletCtrl BulletCtrl => _bulletCtrl;

    protected override void LoadComponents()
    {
        this._bulletCtrl = GameObject.FindAnyObjectByType<BulletCtrl>();
    }

    protected override void Update()
    {
        this.Shoot();
    }

    protected void Shoot()
    {
        if (!Input.GetKeyDown(KeyCode.Space)) return;

        Bullet bullet = this.Spawner();
        Debug.Log($"shooting - transform: {bullet.transform.position}");
    }

    protected Bullet Spawner()
    {
        Bullet bullet = this._bulletCtrl.BulletPool.GetBullet();
        bullet.transform.position = this._bulletCtrl.PlayerCtrl.PlayerPrefab.transform.position;
        bullet.transform.rotation = this._bulletCtrl.PlayerCtrl.PlayerPrefab.transform.rotation;
        return bullet;
    }
}
