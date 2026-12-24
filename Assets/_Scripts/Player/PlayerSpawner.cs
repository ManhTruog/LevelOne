using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : ManhMonoBehaviour
{
    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    [SerializeField] private Vector2 _randomPos;
    public Vector2 RandomPos => _randomPos;

    protected override void LoadComponents()
    {
        this._playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
    }

    protected override void Start()
    {
        this.RandomSpawn();
    }

    protected virtual void RandomSpawn()
    {
        this._randomPos.x = Random.Range(-6f, 6f);
        this._randomPos.y = Random.Range(-6f, 6f);

        PlayerCtrl.Rb2d.position = this._randomPos;
    }
}
