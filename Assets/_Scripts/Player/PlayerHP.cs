using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHP : ManhMonoBehaviour
{
    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    [SerializeField] private int _hp = 5;
    public int HP => _hp;

    [SerializeField] private bool _isDead;
    public bool IsDead => _isDead;
    protected override void LoadComponents()
    {
        this._playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
    }

    public virtual void ReceiveDamage(int damage)
    {
        if (this._isDead) return;

        this._hp -= damage;
        Debug.Log($"Collision detection - curent HP: {this._hp}");
        if (this._hp <= 0) this.Dead();
    }

    public bool Dead()
    {
        Debug.Log("Player die !");
        return _isDead == true;
    }



}
