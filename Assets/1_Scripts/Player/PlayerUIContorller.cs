using UnityEngine.UI;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using static Unity.Burst.Intrinsics.X86.Avx;
public class PlayerUIContorller : MonoBehaviour
{
    [SerializeField] private List<Sprite> _sprites;// 0 Grass, 1 Upgrade, 2 Money,
    [SerializeField] private GameObject _animatedUIPrefab;
    [SerializeField] private List<GameObject> _poolObjects;

    private RectTransform _rectTransform;
    private Vector3 _screenPos;
    private void Start() {
        for (int i = 0; i < _poolObjects.Count; i++) { 
            _poolObjects[i] = Instantiate(_animatedUIPrefab,transform);
            //_poolObjects[i].SetActive(false);
        }

    }
    public void PlayCollectAnimation(Vector3 pos, TypeOfItem typeOfItem) {

        _screenPos = Camera.main.WorldToScreenPoint(pos);
        Debug.Log(_screenPos);
        

        switch (typeOfItem) {
            case TypeOfItem.Grass: {
                    InstantiateUI(_sprites[0]);
                    break;
                }
            case TypeOfItem.Upgrade: {
                    InstantiateUI(_sprites[1]);
                    break;
                }
            case TypeOfItem.Casscashbox: {
                    InstantiateUI(_sprites[2]);
                    break;
                }
        }
    }
    void InstantiateUI(Sprite sprite) {
        Debug.Log("InstantiateUI");
        for (int i = 0; i < _poolObjects.Count; i++) {
            if (_poolObjects[i].gameObject.activeInHierarchy)
                continue;
            else {
                _poolObjects[i].gameObject.SetActive(true);
                _poolObjects[i].GetComponent<RectTransform>().position = _screenPos;
                _poolObjects[i].GetComponent<Image>().sprite = sprite;
                break;
            }

        }
    }
}
