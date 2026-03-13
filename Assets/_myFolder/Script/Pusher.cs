using UnityEngine;
using UnityEngine.InputSystem;

public class Pusher : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private MouseClicker _mouseClicker;
    [SerializeField] private float _forceMultiplicator = 10;

    [SerializeField] private InputActionReference _pointerPositionAction;

    private Vector2 _pointerPosition;
    private Vector3 _worldPointerPosition;
    private Vector3 _direction;
    private bool _isActive = false;


    private void OnEnable()
    {
        _pointerPositionAction.action.performed += ctx => _pointerPosition = ctx.ReadValue<Vector2>();
        _pointerPositionAction.action.Enable();
        _mouseClicker.Hitted += ActivateForce;
        _mouseClicker.Released += DeactivateForce;
    }

    private void Update()
    {
        if (_isActive == true)
        {
            CalculateDeltaPosition();
        }
    }

    private void CalculateDeltaPosition()
    {
        _worldPointerPosition = GetPosition();

        if (_worldPointerPosition != Vector3.zero)
        {
            Vector3 _positionClick = new Vector3(_worldPointerPosition.x, transform.position.y, _worldPointerPosition.z);
            _direction = (_worldPointerPosition - transform.position);
        }
    }

    private void FixedUpdate()
    {
        if (_isActive == true)
        {
            _rigidbody.AddForce(_direction * _forceMultiplicator);
        }
    }

    private void OnDisable()
    {
        _mouseClicker.Hitted -= ActivateForce;
        _mouseClicker.Released -= DeactivateForce;
    }

    private Vector3 GetPosition()
    {
        Vector3 screenPos = new Vector3(_pointerPosition.x, _pointerPosition.y, 0);
        Ray ray = _mainCamera.ScreenPointToRay(screenPos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity))
        {
            return hit.point;
        }
        else
        {
            return Vector3.zero;
        }
    }

    private void ActivateForce()
    {
        _isActive = true;
    }

    private void DeactivateForce()
    {
        _isActive = false;
        _direction = Vector3.zero;
    }
}
