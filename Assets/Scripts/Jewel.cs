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

    public Jewel(JewelSO jewelSO, GameObject obj)
    {
        _jewelSO = jewelSO;
        _object = obj;
    }

    public void SetPool(ObjectPool<Jewel> pool)
    {
        _pool = pool;
    }

    public void Merging()
    {
        _isMerging = true;
    }

    public void OnActivate()
    {
        _isMerging = false;
        _jewelMerge.OnMerge += OnMerge;
    }

    public void OnDeactivate()
    {
        _isLocked = false;
        _jewelMerge.OnMerge -= OnMerge;
    }

    public void EnterBox()
    {
        _isLocked = true;
    }
    
    // ================================================================================

    private Vector3 CalculatePosition(Vector3 targetPosition)
    {
        return Vector3.Lerp(transform.position,targetPosition,0.5f);
    }
    
}