using System;
using Random = System.Random;
using System.Collections.Generic;
using UnityEngine;

public class JewelSpawner : MonoBehaviour
{
    [SerializeField] private PoolManager _poolManager;
    [SerializeField] private GameObject _anchor;

    [SerializeField] private List<JewelSO> _jewelList;
    

    private Random _rand = new Random();
    
    private Transform Spawnpoint => _anchor.transform;
    
    public event Action OnSpawn;

    public void Update()
    {
        SpawnJewel();
    }

    private void SpawnJewel()
    {
        int value = _rand.Next(0, 5);
        JewelSO jewelSO = _jewelList[value];
        Jewel jewel =  _poolManager.GetPool(jewelSO).Get();
        jewel.transform.position = Spawnpoint.position;
    }





}
