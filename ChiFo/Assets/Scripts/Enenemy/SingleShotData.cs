using System;
using UnityEngine;

[Serializable]
public struct SingleShotData
{
    [SerializeField] private Transform _singleShotPosition;
    [SerializeField] private  GameObject _prefabSingleShot;
    [SerializeField] private float _coolDown;
    [SerializeField, Range(0f, 1f)] private float _threshold;
    [SerializeField] private float _rotationTime;
    public Transform SingleShotPosition => _singleShotPosition;
    public GameObject PrefabSingleShot => _prefabSingleShot;
    public float CoolDown => _coolDown;
    public float Threshold => _threshold;
    public float RotationTime => _rotationTime;
}