using UnityEngine;
using UnityEngine.Pool;

public class Jewel : MonoBehaviour
{
    private JewelSO _jewelSO;
    private GameObject _object;
    private ObjectPool<Jewel> _pool;

    public Jewel(JewelSO jewelSO, GameObject obj)
    {
        _jewelSO = jewelSO;
        _object = obj;
    }

    public void SetPool(ObjectPool<Jewel> pool)
    {
        _pool = pool;
    }

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }
    
}
