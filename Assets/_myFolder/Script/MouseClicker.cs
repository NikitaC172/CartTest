using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseClicker : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private InputActionReference _click;
    private bool _isActiveted = false;

    public Action Hitted;
    public Action Released;

    private void OnEnable()
    {
        _click.action.performed += Click;
        _click.action.canceled += ReleaseButton;
    }

    private void OnDisable()
    {
        _click.action.performed -= Click;
        _click.action.canceled -= ReleaseButton;
    }

    private void ReleaseButton(InputAction.CallbackContext context)
    {
        if (_isActiveted == true)
        {
            _isActiveted = false;
            Released?.Invoke();
        }
    }

    private void Click(InputAction.CallbackContext context)
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Ray ray = _mainCamera.ScreenPointToRay(mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity))
        {
            if (hit.collider.TryGetComponent<Handle>(out Handle handle))
            {
                Debug.Log("Попал");
                _isActiveted = true;
                Hitted?.Invoke();

            }
            else
            {
                Debug.Log("Мимо");
            }
        }
    }
}
