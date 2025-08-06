using System.Threading.Tasks;
using UnityEngine;

public class Unit : MonoBehaviour
{

    private Vector3 _movePoint;
    private Vector3 _casBoxPos;
    private Rigidbody _rb;
    private float _speed = 2;
    [SerializeField] private Animator _animator;
     private void Awake() {
        _rb = GetComponent<Rigidbody>();    

    }
    // Update is called once per frame
    void Update()
    {
        if(Vector3.Distance(transform.position, _movePoint) > 0.2f) {
            _rb.linearVelocity =  (_movePoint - transform.position).normalized * _speed;
            transform.rotation = Quaternion.Lerp(transform.rotation,Quaternion.LookRotation(_rb.linearVelocity.normalized,Vector3.up), Time.deltaTime * 4);
            Debug.Log("Unit move point is :" + _movePoint);
        } else {
            Vector3 lookRot = _casBoxPos - transform.position;
            lookRot.y = 0;
            transform.rotation = Quaternion.LookRotation(lookRot,Vector3.up);
        }
        
        _animator.SetFloat("Move", _rb.linearVelocity.magnitude);
    }
    public void SetMovePoint(Vector3 movePoint, Vector3 cashBoxPos) {
        _movePoint = movePoint;
        _casBoxPos = cashBoxPos;
        Debug.Log(transform.name +" new move point is : "+ movePoint);
    }
    public async void GoToExit() {
        _movePoint = new Vector3(10, 0, -3);
        Debug.Log(transform.name + " goes to exit");
        await Task.Delay(2000);
        Destroy(this.gameObject);
    }
}
