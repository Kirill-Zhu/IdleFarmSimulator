using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using Zenject;

public class CharacterController : MonoBehaviour
{

    [SerializeField] private float _moveSpeed = 4;
    [SerializeField] private Transform _graphicsTransform;
    [Inject]
    private PlayerInputs _playerInputs;
    
    private Vector3 _cameraVector;
    private Vector3 moveVector;
    private Rigidbody _rigidbody;
    Quaternion _prevRotarion;
    private NativeArray<Vector3> _moveVectorArray;


    private void Awake() {
        _rigidbody = GetComponent<Rigidbody>();
        _moveVectorArray = new NativeArray<Vector3>(1, Allocator.Persistent);
    }
   
    private void Update() {
        if (_playerInputs.MoveVector.x !=0 ||_playerInputs.MoveVector.y!=0) {
            //Debug.Log("Move");
            //_cameraVector = Camera.main.transform.forward;
            //moveVector = _cameraVector * _playerInputs.MoveVector.y;
            //moveVector += Camera.main.transform.right * _playerInputs.MoveVector.x;
            //moveVector.y = 0;
            //moveVector.Normalize();

            Vector3 cameraForward = Camera.main.transform.forward;
            Vector3 cameraRight = Camera.main.transform.right;  
            Vector3 moveInputs = _playerInputs.MoveVector;
            Job moveJob = new Job { 
                cameraForward = cameraForward,
                cameraRight = cameraRight,  
                InputVector = moveInputs,
                moveVector = _moveVectorArray,
                MoveSpeed = _moveSpeed
            };
        
            JobHandle handle = moveJob.Schedule();
            handle.Complete();
             _rigidbody.linearVelocity = _moveVectorArray[0];
            
            
            _graphicsTransform.rotation = Quaternion.Lerp(_graphicsTransform.rotation, Quaternion.LookRotation(_moveVectorArray[0], Vector3.up),Time.deltaTime*4);
        } 
    }

    struct Job : IJob {
   
        public Vector3 cameraForward;
        public Vector3 cameraRight;
        public Vector3 InputVector;
        public float MoveSpeed;
        public NativeArray<Vector3> moveVector;
        public void Execute() {
            // Debug.Log("Move input vector is : "+InputVector);
            cameraForward.y = 0;
            cameraForward.Normalize();
            moveVector[0] = cameraForward * InputVector.y;
            cameraRight.y = 0;
            cameraRight.Normalize();
            moveVector[0] += cameraRight * InputVector.x;
          
            moveVector[0] = new Vector3(moveVector[0].x, 0, moveVector[0].z);
            moveVector[0].Normalize();
            moveVector[0]*= MoveSpeed;
          
        }
    }
}
