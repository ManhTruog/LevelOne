using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : ManhMonoBehaviour
{
    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    [SerializeField] private Vector2 _velocity;
    public Vector2 Velocity => _velocity;

    [SerializeField] private float _speed = 3f;

    protected override void LoadComponents()
    {
        this._playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
    }

    protected override void Update()
    {
        this.Move();
    }

    protected virtual Vector2 GetInput()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        return new Vector2(x,y).normalized;
    }

    protected virtual void Move()
    {
        Vector2 direction = this.GetInput();
        this._velocity = direction * this._speed;
        PlayerCtrl.Rb.velocity = this._velocity;
    }

}
