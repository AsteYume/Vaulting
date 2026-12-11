using UnityEngine;

[CreateAssetMenu(fileName = "Jewel", menuName = "Scriptable Objects/Jewel")]
public class JewelSO : ScriptableObject
{
    [SerializeField] private JewelSO nextJewel;
    [SerializeField] private GameObject jewelPrefab;
    [SerializeField] private int score;
    
    public GameObject JewelPrefab => jewelPrefab;
    public JewelSO NextJewel => nextJewel;
    public int Score => score;
}
