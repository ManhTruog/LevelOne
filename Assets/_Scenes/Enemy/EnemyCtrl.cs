using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class EnemyCtrl : ManhMonoBehaviour
{
    [Header("Enemy Ctrl")]

    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    [SerializeField] private EnemySpawner _enemySpawner;
    public EnemySpawner EnemySpawner => _enemySpawner;

    [SerializeField] private EnemyFollower _enemyFollow;
    public EnemyFollower EnemyFollow => _enemyFollow;

    [SerializeField] private GameObject _enemyPrefab;
    public GameObject EnemyPrefab => _enemyPrefab;

    [SerializeField] private Rigidbody2D _rb;
    public Rigidbody2D Rb => _rb;
    [SerializeField] private CircleCollider2D _circle;
    public CircleCollider2D Circle => _circle;

    protected override void LoadComponents()
    {
        this._playerCtrl = GameObject.FindAnyObjectByType<PlayerCtrl>();
        this._enemySpawner = GameObject.FindAnyObjectByType<EnemySpawner>();
        this._enemyFollow = GetComponentInChildren<EnemyFollower>();
        this._enemyPrefab = GameObject.FindWithTag("Enemy");
        this._rb = transform.parent.GetComponent<Rigidbody2D>();
        this.LoadCollider();
    }

    protected void LoadCollider()
    {
        this._circle = transform.parent.GetComponent<CircleCollider2D>();
        this._circle.isTrigger = true;
        this._circle.radius = 1;
    }
}
