using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    public float dropSpeed = -0.03f;
    public string penaltyTag = "Gapple";
    public int missPenalty = 5;

    GameDirector director;

    void Start()
    {
        director = FindFirstObjectByType<GameDirector>();
    }

    void Update()
    {
        transform.Translate(0, dropSpeed, 0);
        if (transform.position.y < -1.0f)
        {
            if (director != null && CompareTag(penaltyTag))
            {
                director.AddScore(-missPenalty);
            }
            Destroy(gameObject);
        }
    }
}