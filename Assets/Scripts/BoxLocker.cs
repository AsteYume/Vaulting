using UnityEngine;

public class BoxLocker : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // jewel인지 확인
        // jewel 합체시 구독을 해제하는 용도로 릴리즈 이벤트 구독
    }

    private void OnTriggerExit(Collider other)
    {
        
    }
    
    // 범위 안에 있는 동안에는 0으로 유지시키고
    // 합체 되지 않았으나 범위 밖으로 나가면 델타타임 누적
    
    
    
    // 상자 안에 1초이상 머물렀으면
    // 잡기를 해제하고 islocked를 true로
}
