using UnityEngine;

public class JewelBarrier : MonoBehaviour
{
    private const int JewelLayer = 1 << 8;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != JewelLayer) return;
        Jewel jewel = other.GetComponent<Jewel>();
        
        jewel.EnterBox();
    }
}
