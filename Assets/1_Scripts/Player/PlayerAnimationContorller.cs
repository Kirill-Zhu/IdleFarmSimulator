using UnityEngine;

public class PlayerAnimationContorller : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Rigidbody _rb;
    private void Awake() {
        _rb = GetComponent<Rigidbody>();
    }
    private void Update() {
        
        _animator.SetFloat("MoveMotion", _rb.linearVelocity.magnitude);
    }
    public void CutGrass() {
        _animator.SetTrigger("Cut");
    }
}
