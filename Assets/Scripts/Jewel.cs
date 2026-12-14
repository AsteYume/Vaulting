using System;
using UnityEngine;
using UnityEngine.Pool;

public class Jewel : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    
    private JewelSO _jewelSO;
    private GameObject _object;
    private ObjectPool<Jewel> _pool;
    private bool _isLocked;
    private bool _isMerging;
    private JewelMerge _jewelMerge;
    private Rigidbody _rigidbody;
    
    public bool IsLocked => _isLocked;
    public bool IsMerging => _isMerging;
    public JewelSO JewelSO => _jewelSO;
    public Rigidbody Rigidbody => _rigidbody;
    
    public event Action<Jewel, Jewel> OnMerge;

    private void Awake()
    {
        _jewelMerge = GetComponent<JewelMerge>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void SetJewelData(JewelSO jewelSO)
    {
        _jewelSO = jewelSO;
    }

    public void SetPool(ObjectPool<Jewel> pool)
    {
        _pool = pool;
    }

    public void SetIsMerging(bool value)
    {
        _isMerging = value;
    }

    public void OnActivate()
    {
        _isLocked = false;
        SetIsMerging(false);
    }

    public void OnDeactivate()
    {
    }

    public void EnterBox()
    {
        _isLocked = true;
    }

    public void Merge(Jewel main, Jewel target)
    {
        OnMerge?.Invoke(main,target);
    }
    
    // ================================================================================

    private Vector3 CalculatePosition(Vector3 targetPosition)
    {
        return Vector3.Lerp(transform.position,targetPosition,0.5f);
    }
    
}