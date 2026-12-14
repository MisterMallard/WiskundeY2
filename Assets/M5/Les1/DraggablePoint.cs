using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class DraggablePoint : MonoBehaviour
{
    [SerializeField]InputActionReference PointAction;
    [SerializeField]InputActionReference PressAction;

    public bool isDragging = false;
	private void OnEnable()
	{
		PointAction.action.Enable();
        PressAction.action.Enable();

        PressAction.action.started += OnPress;
        PressAction.action.canceled += OnRelease;
    }

    private void OnDisable()
	{
		PointAction.action.Disable();
        PressAction.action.Disable();

        PressAction.action.started -= OnRelease;
        PressAction.action.canceled -= OnPress;
	}
	void Start()
    {
        
    }


    void Update()
    {
        if (!isDragging)
        {
            return;
        }

        Vector3 mousePosition = PointAction.action.ReadValue<Vector2>();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        worldPosition.z = 0f;
        transform.position = worldPosition;


     }

    public void OnPress(InputAction.CallbackContext context)
    {
        Vector2 mousePosition = PointAction.action.ReadValue<Vector2>();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        worldPosition.z = 0f;

        Collider2D hit = Physics2D.OverlapPoint(worldPosition);

        if (hit != null && hit.gameObject == gameObject)
        {
            isDragging = true;
        }
    }

    void OnRelease(InputAction.CallbackContext context){
        isDragging = false;
    }
}
