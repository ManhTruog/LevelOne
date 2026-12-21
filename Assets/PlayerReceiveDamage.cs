using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerReceiveDamage : ManhMonoBehaviour
{
    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    protected override void LoadComponents()
    {
        this._playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (!collider.CompareTag("Enemy")) return;
        
        PlayerHealth playerHP = this._playerCtrl.GetComponentInChildren<PlayerHealth>();
        if (playerHP == null)
        {
            Debug.Log($"Khong lay dc playerHP");
            return;
        }
        playerHP.ReceiveDamage(1);
    }

   
}
