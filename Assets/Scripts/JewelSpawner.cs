using System;
using Random = System.Random;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class JewelSpawner : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private PoolManager _poolManager;
    [SerializeField] private GameObject _anchor;

    [SerializeField] private List<JewelSO> _jewelList;

    private const float SpawnTimer = 0.1f;

    [SerializeField] private Jewel _jewel;

    private float _timer;
    private Random _rand = new Random();
    
    private bool IsJewelEmpty => _jewel == null || _jewel.IsLocked;
    private Transform Spawnpoint => _anchor.transform;

    private void Update()
    {
        Timer();
    }

    private void Timer()
    {
        _timer = IsJewelEmpty ? _timer + Time.deltaTime : 0;
        if (_timer >= SpawnTimer) SpawnJewel();
    }

    private void ClearNewJewel(Jewel main, Jewel target)
    {
        _jewel = null;
    }

    public void MergeJewel(Jewel main, Jewel target)
    {
        ObjectPool<Jewel> pool = _poolManager.GetPool(main.JewelSO);
        if (main.gameObject.activeSelf) pool.Release(main);
        if (target.gameObject.activeSelf) pool.Release(target);
        if (main.JewelSO.Type != JewelEnum.White)
        {
            JewelSO jewel = main.JewelSO;
            Vector3 position = Vector3.Lerp(main.transform.position,target.transform.position,0.5f);
            SpawnMergedJewel(jewel, position);
        }
    }

    private void SpawnJewel()
    {
        _timer = 0f;
        int value = _rand.Next(0, 5);
        JewelSO jewelSO = _jewelList[value];
        _jewel = _poolManager.GetPool(jewelSO).Get();
        _jewel.RemoveVector();
        _jewel.transform.position = Spawnpoint.position;
        _jewel.transform.rotation = Quaternion.identity;
        _jewel.OnMerge += ClearNewJewel;
        _jewel.CheckBox(false);
        _jewel.SetIsMerging(false);
    }

    private void SpawnMergedJewel(JewelSO jewelSO, Vector3 position)
    {
        _gameManager.GetScore((int)jewelSO.Type);
        Jewel jewel = _poolManager.GetPool(jewelSO.NextJewel).Get();
        jewel.RemoveVector();
        jewel.transform.position = position;
        jewel.transform.rotation = Quaternion.identity;
        jewel.CheckBox(true);
        jewel.SetIsMerging(false);
    }
}