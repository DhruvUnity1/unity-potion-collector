using UnityEngine;

[CreateAssetMenu(fileName = "PotionData", menuName = "Game/Potion Data")]
public class PotionData : ScriptableObject
{
    public string potionName;
    [Range(1, 100)]
    public int potency;
    public Sprite icon;
    [TextArea(3, 5)]
    public string description;
    public GameObject prefab;
    public int scoreValue;
    public Color potionColor = Color.blue;
}