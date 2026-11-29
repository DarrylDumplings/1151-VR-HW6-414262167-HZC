using UnityEngine;
using UnityEngine.InputSystem;

public class Basket : MonoBehaviour
{
    public float catchHeight = 0.2f;
    public float xzTolerance = 0.5f;
    public int appleScore = 5;
    public int bombScore = -10;

    GameDirector director;

    void Start()
    {
        Application.targetFrameRate = 60;
        director = FindFirstObjectByType<GameDirector>();
    }

    void Update()
    {
        if (director != null && director.IsGameOver) return;

        HandleClick();
        CheckTag("Apple", appleScore);
        CheckTag("Gapple", appleScore);
        CheckTag("Bomb", bombScore);
    }

    void HandleClick()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore))
            {
                float x = Mathf.RoundToInt(hit.point.x);
                float z = Mathf.RoundToInt(hit.point.z);
                transform.position = new Vector3(x, 0, z);
            }
        }
    }

    void CheckTag(string tagName, int score)
    {
        foreach (GameObject item in GameObject.FindGameObjectsWithTag(tagName))
        {
            Vector3 p = item.transform.position;
            bool sameXZ = Mathf.Abs(p.x - transform.position.x) <= xzTolerance
                       && Mathf.Abs(p.z - transform.position.z) <= xzTolerance;

            if (sameXZ && p.y <= catchHeight)
            {
                if (director != null) director.AddScore(score);
                Destroy(item);
            }
        }
    }
}