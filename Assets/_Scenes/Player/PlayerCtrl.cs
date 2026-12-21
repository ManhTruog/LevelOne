using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerCtrl : ManhMonoBehaviour
{
    [Header("Player Ctrl")]
    [SerializeField] private GameObject _playerPrefab;
    public GameObject PlayerPrefab => _playerPrefab;

    [SerializeField] private Rigidbody2D _rb;
    public Rigidbody2D Rb => _rb;
    [SerializeField] private CircleCollider2D _circle;
    public CircleCollider2D Circle => _circle;

    [SerializeField] private PlayerSpawner _playerSpawner;
    public PlayerSpawner PlayerSpawner => _playerSpawner;

    [SerializeField] private PlayerMovement _playerMovement;
    public PlayerMovement PlayerMovement => _playerMovement;

    [SerializeField] private PlayerHealth _playerHealth;
    public PlayerHealth PlayerHealth => _playerHealth;

    protected override void LoadComponents()
    {
        this._playerPrefab = GameObject.FindWithTag("Player");
        this._playerSpawner = GetComponentInChildren<PlayerSpawner>();
        this._playerMovement = GetComponentInChildren<PlayerMovement>();
        this._playerHealth = GetComponentInChildren<PlayerHealth>();
        this._rb = transform.parent.GetComponent<Rigidbody2D>();
        this.LoadCollider();
    }

    protected void LoadCollider()
    { 
        this._circle = GetComponentInChildren<CircleCollider2D>();
        this._circle.isTrigger = true;
        this._circle.radius = 1;
    }
}
