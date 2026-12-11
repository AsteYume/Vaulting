using UnityEngine;

[CreateAssetMenu(fileName = "Jewel", menuName = "Scriptable Objects/Jewel")]
public class JewelSO : ScriptableObject
{
    [SerializeField] private JewelSO nextJewel;
    [SerializeField] private Jewel jewelPrefab;
    [SerializeField] private JewelEnum type;
    
    public Jewel JewelPrefab => jewelPrefab;
    public JewelSO NextJewel => nextJewel;
    public JewelEnum Type => type;
}
