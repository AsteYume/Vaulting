using System;
using UnityEngine;
using System.Collections.Generic;

public class BoxLocker : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    
    private const float TimeLimit = 1f;
    private const int JewelLayer = 10;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.layer != JewelLayer) return;
        Jewel jewel = other.GetComponentInParent<Jewel>();
        if (!jewel.IsInBox) AddJewel(jewel);
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer != JewelLayer) return;
        Jewel jewel = other.GetComponentInParent<Jewel>();
        if (jewel.IsInBox) ReleaseJewel(jewel);
    }

    private void AddJewel(Jewel jewel)
    {
        jewel.CheckBox(true);
    }

    private void ReleaseJewel(Jewel jewel)
    {
        jewel.CheckBox(false);
    }
    
    


    // jewel인지 확인
    // jewel 합체시 구독을 해제하는 용도로 릴리즈 이벤트 구독


    
    // 합쳐질때 뉴쥬얼과 쥬얼리스트에서 제외함
    

    
    
    // 범위 안에 있는 동안에는 0으로 유지시키고
    // 합체 되지 않았으나 범위 밖으로 나가면 델타타임 누적
    
    
    
    // 상자 안에 1초이상 머물렀으면
    // 잡기를 해제하고 isLocked를 true로
}
