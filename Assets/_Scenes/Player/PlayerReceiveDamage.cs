using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class PlayerReceiveDamage : ManhMonoBehaviour
{
    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    [SerializeField] private CircleCollider2D _circle;
    public CircleCollider2D Circle => _circle;

    protected override void LoadComponents()
    {
        this._playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
        this.LoadCollider();
    }

    protected void LoadCollider()
    {
        this._circle = GetComponent<CircleCollider2D>();
        this._circle.isTrigger = true;
        this._circle.radius = 1;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (!collider.CompareTag("Enemy")) return;
        
        PlayerHP playerHP = this._playerCtrl.GetComponentInChildren<PlayerHP>();
        if (playerHP == null)
        {
            Debug.Log($"Cant define playerHP");
        }
        playerHP.ReceiveDamage(1);
    }

   
}
