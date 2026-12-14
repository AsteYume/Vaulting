using System;
using Random = System.Random;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class JewelSpawner : MonoBehaviour
{
    [SerializeField] private PoolManager _poolManager;
    [SerializeField] private GameObject _anchor;

    [SerializeField] private List<JewelSO> _jewelList;

    private Jewel _jewel;
    

    private Random _rand = new Random();
    
    private bool IsJewelPlaced => _jewel == null || _jewel.IsLocked;
    private Transform Spawnpoint => _anchor.transform;

    private void Update()
    {
        SpawnJewel();
    }

    public void MergeJewel(Jewel main, Jewel target)
    {
        ObjectPool<Jewel> pool = _poolManager.GetPool(main.JewelSO);
        if (main.gameObject.activeSelf) pool.Release(main);
        if (target.gameObject.activeSelf) pool.Release(target);
        if (main.JewelSO.Type != JewelEnum.White)
        {
            JewelSO jewel = main.JewelSO;
            Vector3 position = (main.transform.position + target.transform.position) / 2;
            SpawnMergedJewel(jewel, position);
        }
    }

    public void SpawnJewel()
    {
        if (!IsJewelPlaced) return; 
        int value = _rand.Next(0, 5);
        JewelSO jewelSO = _jewelList[value];
        _jewel = _poolManager.GetPool(jewelSO).Get();
        _jewel.transform.position = Spawnpoint.position;
    }

    private void SpawnMergedJewel(JewelSO jewelSO, Vector3 position)
    {
        Jewel jewel = _poolManager.GetPool(jewelSO.NextJewel).Get();
        jewel.transform.position = position;
    }





}
