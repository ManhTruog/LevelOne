using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : ManhMonoBehaviour
{
    public float Speed;
    public int Damage;
    public bool _isHit;


    public void ResetData()
    { 
        this.Speed = 0;
        this.Damage = 0;
        this._isHit = false;
    }
}
