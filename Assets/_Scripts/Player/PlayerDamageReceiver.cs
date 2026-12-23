using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class PlayerDamageReceiver : ManhMonoBehaviour
{
    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    [SerializeField] private CircleCollider2D _cc2D;
    public CircleCollider2D Circle => _cc2D;

    protected override void LoadComponents()
    {
        this._playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
        this.LoadCollider();
    }

    protected void LoadCollider()
    {
        this._cc2D = GetComponent<CircleCollider2D>();
        this._cc2D.isTrigger = true;
        this._cc2D.radius = 1;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (!collider.transform.root.CompareTag("Enemy")) return;
        
        PlayerHP playerHP = this._playerCtrl.GetComponentInChildren<PlayerHP>();
        if (playerHP == null)
        {
            Debug.Log($"Cant define playerHP",transform);
        }
        playerHP.ReceiveDamage(1);
    }

   
}
