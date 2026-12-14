using UnityEngine;

public class Les8 : MonoBehaviour
{
    [SerializeField] Transform[] Points;
    [SerializeField] pLine[] Lines;
    [SerializeField] GVector[] Vectors;
	void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //LineRenderer.SetPosition(1, new Vector3(vector.magnitude - 0.2f, 0, 0));
        Vectors[0].transform.position = Points[0].position;
        Vectors[0].vector = Points[1].position - Points[0].position;
        
    }
}
