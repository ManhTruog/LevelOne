using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCtrl : ManhMonoBehaviour
{
    [SerializeField] private Camera _camera;
    public Camera Camera => _camera;

    [SerializeField] private PlayerCtrl _playerCtrl;
    public PlayerCtrl PlayerCtrl => _playerCtrl;

    [SerializeField] private CameraFollower _cameraFollower;
    public CameraFollower CameraFollower => _cameraFollower;

    protected override void LoadComponents()
    {
        this._camera = GameObject.FindFirstObjectByType<Camera>();
        this._playerCtrl = GameObject.FindFirstObjectByType<PlayerCtrl>();
        this._cameraFollower = GetComponentInChildren<CameraFollower>();
    }
}
