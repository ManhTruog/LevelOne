using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamageReceiver : ManhMonoBehaviour
{
    [SerializeField] private EnemyCtrl _enemyCtrl;
    public EnemyCtrl EnemyCtrl => _enemyCtrl;

    [SerializeField] private CircleCollider2D _cc2D;
    public CircleCollider2D Circle => _cc2D;

    protected override void LoadComponents()
    {
        this._enemyCtrl = transform.parent.GetComponent<EnemyCtrl>();
        this.LoadCollider();
    }

    protected void LoadCollider()
    {
        this._cc2D = GetComponent<CircleCollider2D>();
        this._cc2D.isTrigger = true;
        this._cc2D.radius = 1;
    }

    //private void OnTriggerEnter2D(Collider2D collider)
    //{
    //    if (!collider.CompareTag("Player")) return;


    //}
}
