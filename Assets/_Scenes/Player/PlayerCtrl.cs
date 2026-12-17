using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerCtrl : ManhMonoBehaviour
{
    [SerializeField] private PlayerSpawner _playerSpawner;
    public PlayerSpawner PlayerSpawner => _playerSpawner;

    [SerializeField] private PlayerMovement _playerMovement;
    public PlayerMovement PlayerMovement => _playerMovement;

    [SerializeField] private GameObject _playerPrefab;
    public GameObject PlayerPrefab => _playerPrefab;

    [SerializeField] private Rigidbody2D _rb;
    public Rigidbody2D Rb => _rb;

    protected override void LoadComponents()
    {
        this._playerSpawner = GetComponentInChildren<PlayerSpawner>();
        this._playerMovement = GetComponentInChildren<PlayerMovement>();
        this._rb = transform.parent.GetComponent<Rigidbody2D>();
    }
}
