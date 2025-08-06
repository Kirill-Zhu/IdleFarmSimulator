using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using Zenject;

public class Grass : MonoBehaviour
{
    CurrentGrassState _currentState;
    [SerializeField] private GameObject _grassGraphics;
    private float _growModifier = 0.05f;
    private float _maxYScale = 2;
    [SerializeField] private ParticleSystem _particle;

    private void Awake() {
        _grassGraphics = transform.GetChild(0).gameObject;
    }
    private void Start() {
        _currentState = new GrowingGrassState();

    }
    private void Update() {
        _currentState.UpdateState(this);
    }
    [ContextMenu("CutGrass")]
    public void CutGrass() {
       
        //Cut Animation and effects
        _particle.Play();
      
        //
        _currentState = new GrowingGrassState();
        var localScale = _grassGraphics.transform.localScale;
        localScale.y = default(float);
        _grassGraphics.transform.localScale = localScale;
    }
    public int GetValue() {
        return Mathf.RoundToInt(_grassGraphics.transform.localScale.y);
    }
    public bool CanCut() {
        if(_grassGraphics.transform.localScale.y<0.5f)
            return false;
        return true;
    }
    public void AddGrassScale() {

        if (_grassGraphics.transform.localScale.y >= _maxYScale) {
            _currentState = new IdleGrassState();
            return;
        }

      
        var localScale = _grassGraphics.transform.localScale;
        localScale.y += Time.deltaTime *_growModifier;
        _grassGraphics.transform.localScale = localScale;

    }
  
    
}
