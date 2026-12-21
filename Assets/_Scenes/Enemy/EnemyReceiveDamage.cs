using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyReceiveDamage : ManhMonoBehaviour
{
    [SerializeField] private EnemyCtrl _enemyCtrl;
    public EnemyCtrl EnemyCtrl => _enemyCtrl;

    [SerializeField] private CircleCollider2D _circle;
    public CircleCollider2D Circle => _circle;

    protected override void LoadComponents()
    {
        this._enemyCtrl = transform.parent.GetComponent<EnemyCtrl>();
        this.LoadCollider();
    }

    protected void LoadCollider()
    {
        this._circle = GetComponentInChildren<CircleCollider2D>();
        this._circle.isTrigger = true;
        this._circle.radius = 1;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (!collider.CompareTag("Player")) return;


    }
}
