using System;
using UnityEngine;

public class JewelMerge : MonoBehaviour
{
    private Jewel _jewel;

    private void Awake() => Init();

    private void Init()
    {
        _jewel = GetComponent<Jewel>();
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (_jewel.IsMerging
            || !collision.gameObject.TryGetComponent(out Jewel jewel)
            || jewel.JewelSO.Type != _jewel.JewelSO.Type
            || jewel.IsMerging
            || GetInstanceID() > jewel.GetInstanceID()) return;
        _jewel.SetIsMerging(true);
        jewel.SetIsMerging(true);
        _jewel.Merge(_jewel,jewel);
    }
}
