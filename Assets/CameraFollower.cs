using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollower : ManhMonoBehaviour
{
    [SerializeField] private CameraCtrl _cameraCtrl;
    public CameraCtrl CameraCtrl => _cameraCtrl;

    [SerializeField] private GameObject _target;
    public GameObject Target => _target;

    [SerializeField] private Vector3 _velocity;
    [SerializeField] private float _smoothTime = 0.2f;
    [SerializeField] private Vector3 _offset = new Vector3(0,0,-10);

    protected override void LoadComponents()
    {
        this._cameraCtrl = transform.parent.GetComponent<CameraCtrl>();
        this._target = this._cameraCtrl.PlayerCtrl.PlayerPrefab;
    }

    protected override void LateUpdate()
    {
        this.Follow();
    }

    protected virtual void Follow()
    {
        if (this._target == null) return;

        Vector3 targetPosition = this._target.transform.position + this._offset;

        this._cameraCtrl.Camera.transform.position = Vector3.SmoothDamp
            (
                this._cameraCtrl.Camera.transform.position,
                targetPosition,
                ref this._velocity,
                this._smoothTime

            );
    }

   


}
