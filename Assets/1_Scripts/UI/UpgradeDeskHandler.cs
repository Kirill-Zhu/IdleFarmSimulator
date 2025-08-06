using TMPro;
using UnityEngine;
using Zenject;

public class UpgradeDeskHandler : MonoBehaviour {
    
    [SerializeField] private TextMeshProUGUI _textMesh;

    public void ChangePrice(int newPrice) { 
        Debug.Log("New price is: " + newPrice);
        _textMesh.text = newPrice.ToString() + " Gold neded for upgrade";
    }
  

}
