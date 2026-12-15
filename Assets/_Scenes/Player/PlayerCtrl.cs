using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerCtrl : ManhMonoBehaviour
{
    [SerializeField] private PlayerSpawner _playerSpawner;
    public PlayerSpawner PlayerSpawner => _playerSpawner;

    [SerializeField] private PlayerMovement _playerMovement;
    public PlayerMovement PlayerMovement => _playerMovement;

    [SerializeField] private Rigidbody2D _rb;
    public Rigidbody2D Rb => _rb;

    protected override void LoadComponents()
    {
        this._playerSpawner = GetComponentInChildren<PlayerSpawner>();
        this._playerMovement = GetComponentInChildren<PlayerMovement>();
        this._rb = GetComponent<Rigidbody2D>();
    }
}
