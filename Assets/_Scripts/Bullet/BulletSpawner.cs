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

    public void Shoot()
    {
        if (!Input.GetKeyDown(KeyCode.Space)) return;

        Bullet bullet = this.Spawner();
        bullet.IsShooting();

        PlayerMovement playerMovement = this._bulletCtrl.PlayerCtrl.PlayerMovement;

        BulletMovement move = bullet.GetComponentInChildren<BulletMovement>();
        move.BulletActive(playerMovement.LastDirection);
    }

    public Bullet Spawner()
    {
        Bullet bullet = this._bulletCtrl.BulletPool.GetBullet();
        bullet.transform.position = this._bulletCtrl.PlayerCtrl.PlayerPrefab.transform.position;
        bullet.transform.rotation = this._bulletCtrl.PlayerCtrl.PlayerPrefab.transform.rotation;
        return bullet;
    }
}
