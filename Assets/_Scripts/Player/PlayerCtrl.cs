using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerCtrl : ManhMonoBehaviour
{
    [Header("Player Ctrl")]
    [SerializeField] private GameObject _playerPrefab;
    public GameObject PlayerPrefab => _playerPrefab;

    [SerializeField] private Rigidbody2D _rb2d;
    public Rigidbody2D Rb2d => _rb2d;

    [SerializeField] private PlayerDamageReceiver _playerReceiveDamage;
    public PlayerDamageReceiver PlayerReceiveDamage => _playerReceiveDamage;

    [SerializeField] private PlayerRandomSpawner _playerRandomSpawner;
    public PlayerRandomSpawner PlayerRandomSpawner => _playerRandomSpawner;

    [SerializeField] private PlayerMovement _playerMovement;
    public PlayerMovement PlayerMovement => _playerMovement;

    [SerializeField] private PlayerHP _playerHealth;
    public PlayerHP PlayerHealth => _playerHealth;

    protected override void LoadComponents()
    {
        this._playerPrefab = GameObject.FindWithTag("Player");
        this._playerRandomSpawner = GetComponentInChildren<PlayerRandomSpawner>();
        this._playerMovement = GetComponentInChildren<PlayerMovement>();
        this._playerHealth = GetComponentInChildren<PlayerHP>();
        this._playerReceiveDamage = GetComponentInChildren<PlayerDamageReceiver>();
        this._rb2d = transform.parent.GetComponent<Rigidbody2D>();
        this._rb2d.gravityScale = 0;
    }


}
