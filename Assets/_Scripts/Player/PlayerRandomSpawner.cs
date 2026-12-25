using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRandomSpawner : ManhMonoBehaviour
{
    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    [SerializeField] private Vector2 _randomPos;
    public Vector2 RandomPos => _randomPos;

    [SerializeField] private bool _isSpawn;
    public bool IsSpawn => _isSpawn;

    protected override void LoadComponents()
    {
        this._playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
    }

    protected override void Awake()
    {
        this.RandomSpawn();
    }

    protected virtual void RandomSpawn()
    {
        this._randomPos.x = Random.Range(-6f, 6f);
        this._randomPos.y = Random.Range(-6f, 6f);

        PlayerCtrl.Rb2d.position = this._randomPos;
        this._isSpawn = true;
    }
}
