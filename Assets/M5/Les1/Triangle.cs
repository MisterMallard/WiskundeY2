using UnityEngine;

public class Triangle : MonoBehaviour
{
	[SerializeField] private Transform[] Points;
	private LineRenderer lineRenderer;

	void Start(){
		lineRenderer = GetComponent<LineRenderer>();

		lineRenderer.positionCount = 4;
		lineRenderer.startWidth = 0.1f;
		lineRenderer.endWidth = 0.1f;

		lineRenderer.useWorldSpace = true;

	}

	private void Update()
	{
		lineRenderer.SetPosition(0, Points[0].position);
		lineRenderer.SetPosition(1, Points[1].position);
		lineRenderer.SetPosition(2, Points[2].position);
		lineRenderer.SetPosition(3, Points[0].position);
	}
}
