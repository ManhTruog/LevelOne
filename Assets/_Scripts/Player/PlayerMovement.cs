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

    [SerializeField] private Vector2 _direction;
    public Vector2 Direction => _direction;

    [SerializeField] private Vector2 _lastDirection;
    public Vector2 LastDirection => _lastDirection;

    protected override void LoadComponents()
    {
        this._playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
    }

    protected override void Update()
    {
        this.Move();
    }

    protected virtual Vector2 GetDirection()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        this._direction = new Vector2(x, y).normalized;

        if (this._direction != Vector2.zero)
        {
            this._lastDirection = this._direction;
        }
        return this._direction;
    }

    protected void Rotate(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        this._playerCtrl.Rb2d.rotation = angle;
    }

    protected virtual void Move()
    {
        Vector2 direction = this.GetDirection();
        this.Rotate(direction);
        this._velocity = direction * this._speed;
        this._playerCtrl.Rb2d.velocity = this._velocity;
    }

}
