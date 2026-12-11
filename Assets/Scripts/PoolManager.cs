using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    [SerializeField] private List<JewelSO> _jewels;
    
    private Dictionary<JewelSO, ObjectPool<Jewel>> _pools;

    private void Awake()
    {
        Init();
        ReadJewelList();
    }
    
    // ================================================================================

    private void Init()
    {
        _pools = new Dictionary<JewelSO, ObjectPool<Jewel>>();
    }
    
    private void ReadJewelList()
    {
        foreach (JewelSO jewel in _jewels)
        {
            _pools.Add(jewel,CreatePool(jewel));
        }
    }

    private void FillPool()
    {
        int counts = 2;
        _jewels.Reverse();
        foreach (JewelSO jewel in _jewels)
        {
            var temp = new List<GameObject>();
            for (int i = 0; i < counts; i++)
            {
                temp.Add(_pools[jewel].Get());
            }
            foreach (var obj in temp)
        }
    }
    
    // ================================================================================

    private void FillJewel(JewelSO jewel, int counts)
    {
        var temp = new List<GameObject>();
        for (int i = 0; i < counts; i++)
        {
            temp.Add(_pools[jewel].Get());
        }

        foreach (var obj in temp)
        {
            
        }
    }

    private ObjectPool<Jewel> CreatePool(Jewel jewel)
    {
        return new ObjectPool<Jewel>(
            createFunc: () => CreateJewel(jewel),
            actionOnGet: GetObject,
            actionOnRelease: ReturnObject,
            actionOnDestroy: DestoryObject,
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 100
        );
    }
    
    private Jewel CreateJewel(JewelSO jewelSO)
    {
        GameObject obj = Instantiate(jewelSO.JewelPrefab, transform);
        Jewel jewel = new Jewel(jewelSO, obj);
        obj.SetActive(false);
        return jewel;
    }

    private void GetObject(GameObject obj)
    {
        obj.SetActive(true);
    }

    private void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
    }

    private void DestoryObject(GameObject obj)
    {
        obj.SetActive(false);
        Destroy(obj);
    }
}
