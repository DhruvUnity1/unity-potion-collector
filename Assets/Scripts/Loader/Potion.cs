using UnityEngine;

public class Potion : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] private GameEvent potionCollectedEvent;

    [Header("Data")]
    public PotionData potionData;

    private bool isCollected = false;

    void Start()
    {
        if (potionData != null)
        {
            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = potionData.potionColor;
            }
        }
    }

    void OnMouseDown()
    {
        CollectPotion();
    }

    public void CollectPotion()
    {
        if (isCollected || !GameManager.Instance.isGameActive) return;

        isCollected = true;

        GameEventData data = new GameEventData("PotionCollected")
        {
            potionType = potionData.potionName,
            scoreValue = potionData.scoreValue,
            position = transform.position,
            timestamp = Time.time
        };
        potionCollectedEvent.Raise(data);

        GameManager.Instance.AddScore(potionData.scoreValue, potionData.potionName);
        Destroy(gameObject);
    }
}