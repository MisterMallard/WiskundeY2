using UnityEngine;

public class Les3 : MonoBehaviour
{

    public Vector3 velocity = new Vector3(1, 0, 0);
    public Vector3 acc;
    public GameObject rocket;
    public float mass = 20f;
    public float rocketmass = 1f;
    void Update()
    {


        Vector3 direction = rocket.transform.position - Vector3.zero;
        float distance = direction.magnitude;
        velocity += acc * Time.deltaTime;
        rocket.transform.position += velocity * Time.deltaTime;
        acc = (-mass/distance * distance) * direction.normalized;
        rocket.transform.rotation = Quaternion.LookRotation(Vector3.forward, direction);




    }
}