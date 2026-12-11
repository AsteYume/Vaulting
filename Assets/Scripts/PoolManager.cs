using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private List<JewelSO> _jewels;
    
    private Dictionary<JewelSO, ObjectPool<Jewel>> _pools;

    private void Awake()
    {
        Init();
        ReadJewelList();
        FillPool();
    }
    
    // ================================================================================

    private void Init()
    {
        _pools = new Dictionary<JewelSO, ObjectPool<Jewel>>();
    }
    
    // ================================================================================

    public void MergeJewel(Jewel origin, Vector3 position)
    {
        Jewel nextJewel = _pools[origin.JewelSO.NextJewel].Get();
        nextJewel.transform.position = position;
        _pools[origin.JewelSO].Release(origin);
    }
    
    // ================================================================================

    private ObjectPool<Jewel> GetPool(JewelSO jewelSO)
    {
        return _pools[jewelSO];
    }

    private void FillPool()
    {
        int count = 2;
        _jewels.Reverse();
        foreach (JewelSO jewelSO in _jewels)
        {
            FillJewel(jewelSO, count);
            count++;
        }
    }

    private void FillJewel(JewelSO jewelSO, int count)
    {
        List<Jewel> jewels = new List<Jewel>();
        ObjectPool<Jewel> pool = _pools[jewelSO];
        for (int i = 0; i < count; i++)
        {
            jewels.Add(pool.Get());
        }
        foreach (Jewel jewel in jewels)
        {
            pool.Release(jewel);
        }
    }
    
    private void ReadJewelList()
    {
        foreach (JewelSO jewel in _jewels)
        {
            _pools.Add(jewel,CreatePool(jewel));
        }
    }


    private ObjectPool<Jewel> CreatePool(JewelSO jewelSO)
    {
        return new ObjectPool<Jewel>(
            createFunc: () => CreateObject(jewelSO),
            actionOnGet: GetJewel,
            actionOnRelease: ReleaseJewel,
            actionOnDestroy: DestroyJewel,
            collectionCheck: true,
            defaultCapacity: 32,
            maxSize: 128
        );
    }

    private Jewel CreateObject(JewelSO jewelSO)
    {
        Jewel jewel = Instantiate(jewelSO.JewelPrefab, transform);
        jewel.SetPool(GetPool(jewelSO));
        return jewel;
    }
    
    private void MergeJewel(Jewel main, Jewel target)
    {
        Jewel nextJewel = _pools[main.JewelSO.NextJewel].Get();
        ObjectPool<Jewel> pool = _pools[main.JewelSO];
        nextJewel.gameObject.transform.position = 
            Vector3.Lerp(main.gameObject.transform.position, target.gameObject.transform.position, 0.5f);
        _gameManager.GetScore((int)main.JewelSO.Type);
        pool.Release(main);
        pool.Release(target);
    }
    
    private void GetJewel(Jewel jewel)
    {
        jewel.OnMerge += MergeJewel;
        jewel.gameObject.SetActive(true);
    }

    private void ReleaseJewel(Jewel jewel)
    {
        jewel.OnMerge -= MergeJewel;
        jewel.gameObject.SetActive(false);
    }

    private void DestroyJewel(Jewel jewel)
    {
        jewel.gameObject.SetActive(false);
        Destroy(jewel);
    }
    
    
}
