using System;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class Jewel : MonoBehaviour, IXRSelectFilter
{
    [SerializeField] private GameManager _gameManager;
    
    private XRGrabInteractable _grabInteractable;
    private const float TimeLimit = 1f;
    
    private JewelSO _jewelSO;
    private GameObject _object;
    private ObjectPool<Jewel> _pool;
    private bool _isInBox;
    private bool _isLocked;
    private bool _isMerging;
    private JewelMerge _jewelMerge;
    private Rigidbody _rigidbody;
    private float _timer;
    

    public bool canProcess => isActiveAndEnabled;
    public bool IsInBox => _isInBox;
    public bool IsLocked => _isLocked;
    public bool IsMerging => _isMerging;
    public JewelSO JewelSO => _jewelSO;
    public Rigidbody Rigidbody => _rigidbody;
    
    public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => canProcess;
    
    public event Action<Jewel, Jewel> OnMerge;
    public event Action OnLock;

    private void Awake()
    {
        _grabInteractable = GetComponent<XRGrabInteractable>();
        _jewelMerge = GetComponent<JewelMerge>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!IsLocked) LockTimer();
    }

    private void OnEnable()
    {
        _grabInteractable.selectFilters.Add(this);
    }

    private void OnDisable()
    {
        _grabInteractable.selectFilters.Remove(this);
    }

    private void LockTimer()
    {
        if (!IsInBox)
        {
            _timer = 0;
            return;
        }
        _timer += Time.deltaTime;
        if (_timer > TimeLimit) LockJewel();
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
    }

    private void LockJewel()
    {
        _isLocked = true;
        if (_grabInteractable.isSelected) 
            _grabInteractable.interactionManager.CancelInteractableSelection((IXRSelectInteractable)_grabInteractable);
        OnLock?.Invoke();
    }

    public void Merge(Jewel main, Jewel target)
    {
        OnMerge?.Invoke(main,target);
    }

    public void CheckBox(bool value)
    {
        _isInBox = value;
    }

    public void RemoveVector()
    {
        _rigidbody.linearVelocity = Vector3.zero;
    }
}