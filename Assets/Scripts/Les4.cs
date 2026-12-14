using UnityEngine;

public class Les4 : MonoBehaviour
{
    public Transform planet;
    public float radius = 3f;
    public float speed = 2f;
    public float angle = 0f;
    void Update()
    {
        angle += speed * Time.deltaTime;
        float x = radius * Mathf.Cos(angle);
        float y = radius * Mathf.Sin(angle);
        transform.position = new Vector3(x, y, 0f);
        transform.position += planet.transform.position;
    }
}
