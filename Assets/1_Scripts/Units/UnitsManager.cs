using System.Collections.Generic;

using UnityEngine;

public class UnitsManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> _unitsPrefabList;

    [SerializeField] private Transform _cashBoxTransform;
    [SerializeField] private List<Vector3> _queuePositions;
    public List<Unit> inGameUnits=> _inGameUnitsList;
    [SerializeField] private List<Unit> _inGameUnitsList;
    [SerializeField] private Transform _spawnPos;
    [SerializeField] private float _spawnTime = 15;

    private int _maxUnits = 6;
    private float _timer = 0;

    private void Start() {
        IniciateNewCustomer();
    }
    // Update is called once per frame
    void Update() {
        _timer += Time.deltaTime;
        if (_timer > _spawnTime&&_inGameUnitsList.Count<=_maxUnits) {
            _timer = 0;
            IniciateNewCustomer();
        }
    }
    [ContextMenu("New Customer")]
    public void IniciateNewCustomer() {
        GameObject newRandomUnit = Instantiate(_unitsPrefabList[Random.Range(0, _unitsPrefabList.Count)], transform);//Instantiate Random unit
        newRandomUnit.transform.position = _spawnPos.transform.position;
        newRandomUnit.TryGetComponent<Unit>(out Unit newUnit);

        if (newUnit != null) {
            _inGameUnitsList.Add(newUnit);
        }
        for (int i = 0; i < _inGameUnitsList.Count; i++) {
            _inGameUnitsList[i].SetMovePoint(_queuePositions[i],_cashBoxTransform.position);
        }
     }

    [ContextMenu("Newxt custumer")]
    public void NextCustomer() {
        //GameObject newRandomUnit = Instantiate(_unitsPrefabList[Random.Range(0,_unitsPrefabList.Count)], transform);//Instantiate Random unit
        //newRandomUnit.transform.position = _spawnPos.transform.position;
        //newRandomUnit.TryGetComponent<Unit>(out Unit newUnit);

        //if(newUnit != null) {
        //    _inGameUnitsList.Add(newUnit);
        //}
        for(int i = 0; i < _inGameUnitsList.Count; i++) {
            if (i == 0) {
                continue;
            }
            _inGameUnitsList[i].SetMovePoint(_queuePositions[i-1],_cashBoxTransform.position);
        }


        Unit unit = _inGameUnitsList[0];
        _inGameUnitsList.Remove(unit);

        unit.GoToExit();


    }
}
