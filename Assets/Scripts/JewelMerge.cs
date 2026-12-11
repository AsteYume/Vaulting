using System;
using UnityEngine;

public class JewelMerge : MonoBehaviour
{
    private int _jewelLayer = 1 << 10;
    private Jewel _jewel;

    public event Action<Jewel, Jewel> OnMerge;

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
            || jewel.IsMerging) return;
        _jewel.Merging();
        jewel.Merging();
        OnMerge?.Invoke(_jewel, jewel);
    }
}
