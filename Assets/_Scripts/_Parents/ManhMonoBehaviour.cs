using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManhMonoBehaviour : MonoBehaviour
{
    protected virtual void Start() { }
    protected virtual void Update() { }
    protected virtual void FixedUpdate() { }
    protected virtual void LateUpdate() { }
    protected virtual void OnDestroy() { }
    protected virtual void Reset() 
    {
        this.LoadComponents();
    }
    protected virtual void Awake() 
    {
        this.LoadComponents();
    }

    protected virtual void LoadComponents() { }
    
}
