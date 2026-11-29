using UnityEngine;

public class ItemDrop1 : MonoBehaviour
{
    public float dropSpeed = -0.03f;
    GameDirector director;
    void Update()
    {
        transform.Translate(0, this.dropSpeed, 0);
        if (transform.position.y < -1.0f)
        {
            Destroy(gameObject);
            director.AddScore(-5);
        }
    }
}
