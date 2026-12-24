using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BulletPool : ManhMonoBehaviour
{
    [SerializeField] private BulletCtrl _bulletCtrl;
    public BulletCtrl BulletCtrl => _bulletCtrl;

    [SerializeField] private int _poolSize = 10;
    public int PoolSize => _poolSize;

    [SerializeField] private Queue<Bullet> _bullets = new();
    

    protected override void LoadComponents()
    {
        this._bulletCtrl = GameObject.FindAnyObjectByType<BulletCtrl>();
    }

    protected override void Start()
    {
        this.CreatePool();
    }

    protected virtual void CreatePool()
    {
        for (int i = 0; i < this._poolSize; i++)
        {
            GameObject clone = Instantiate(this._bulletCtrl.BulletPrefab);
            clone.SetActive(false);
            clone.transform.SetParent(this.transform);

            Bullet bullet = clone.GetComponent<Bullet>();
            if (bullet == null)
            {
                Debug.Log("Cant define bullet", transform);
                return;
            }
            

            this._bullets.Enqueue(bullet);
        }
    }

    public Bullet GetBullet()
    {
        Bullet bullet = this._bullets.Dequeue();
        bullet.gameObject.SetActive(true);
        return bullet;
    }

    public void ReleaseBullet(Bullet bullet)
    {
        bullet.ResetData();
        bullet.gameObject.SetActive(false);
        this._bullets.Enqueue(bullet);
    }

}
