using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    public InputAction MoveAction;
    public Vector2 MoveVector => _moveVector;
    private Vector2 _moveVector;

    private void Start() {
        MoveAction = InputSystem.actions.FindAction("Move");
    }

    private void FixedUpdate() {
        _moveVector = MoveAction.ReadValue<Vector2>();

    }
}
