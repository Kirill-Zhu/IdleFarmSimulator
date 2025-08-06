using TMPro;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public float Money => _money;
    [SerializeField] private float _money;

    public float Grass => _grass;  
    [SerializeField] private float _grass;
    [SerializeField] private TextMeshProUGUI _textMeshMoney;
    [SerializeField] private TextMeshProUGUI _textMeshGrass;
    public void AddMoney(int value) {
        _money += value;
       _textMeshMoney.text = _money.ToString();
    }
    public void SpendMoney(int value) {
        if (_money - value <= 0)
            return;

        _money -= value;
        _textMeshMoney.text = _money.ToString();
    }
    public void SellGrass(int value) {
        _grass -= value;
        _textMeshGrass.text = _grass.ToString();
        AddMoney(5);
    }

    public void AddGrass(int value) {
        _grass += value;
        _textMeshGrass.text = _grass.ToString(); 
    }
}
