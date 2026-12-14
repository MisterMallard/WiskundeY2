
using UnityEngine;

public class Les7 : MonoBehaviour
{
    [SerializeField] Transform A;
	[SerializeField] GVector[] Vectors;

    float angle = 0;
	void Start()
    {
        Vectors[1].vector = new Vector3(1,0,0);
        Vectors[2].vector = new Vector3(0,1,0);
    }

    // Update is called once per frame
    void Update()
    {
        Vectors[0].vector = A.position;
        angle = Mathf.Atan2(Vectors[0].vector.y, Vectors[0].vector.x);
        Vectors[1].vector = new Vector3(A.transform.position.x, 0, 0);
		Vectors[2].vector = new Vector3(0, A.transform.position.y, 0);


	}
}
