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

        PlayerCtrl playerCtrl = this._bulletCtrl.PlayerCtrl;
        Vector2 position = playerCtrl.PlayerPrefab.transform.position;
        PlayerMovement playerMovement = playerCtrl.PlayerMovement;


        Bullet bullet = this.Spawner(position);
        bullet.IsShooting();
        BulletMovement bulletMovement = bullet.GetComponentInChildren<BulletMovement>();
        bulletMovement.BulletMove(playerMovement.LastDirection);
    }

    public Bullet Spawner(Vector2 position)
    {
        Bullet bullet = this._bulletCtrl.BulletPool.GetBullet();
        bullet.transform.position = position;
        return bullet;
    }
}
