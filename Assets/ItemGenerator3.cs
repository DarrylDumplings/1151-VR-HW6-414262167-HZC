using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemGenerator3 : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject GapplePrefab;
    public GameObject bombPrefab;
    float span = 0.44f;
    float delta = 0;
    int ratio = 2;
    float speed = -0.08f;

    public void SetParameter(float span, float speed, int ratio)
    {
        this.span = span;
        this.speed = speed;
        this.ratio = ratio;
    }

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0;
            GameObject item;
            int dice = Random.Range(1, 6);
            if (dice <= this.ratio)
            {
                item = Instantiate(bombPrefab);
            }
            else if (dice >= 5)
            {
                item = Instantiate(GapplePrefab);
            }
            else
            {
                item = Instantiate(applePrefab);
            }
            float x = Random.Range(-1, 2);
            float z = Random.Range(-1, 2);
            item.transform.position = new Vector3(x, 4, z);
            item.GetComponent<ItemDrop>().dropSpeed = this.speed;
        }
    }
}