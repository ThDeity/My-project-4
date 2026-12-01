using UnityEngine;
using UnityEngine.UI;

public class CharacterHealth : MonoBehaviour, IDamageble
{
    [SerializeField] private float _maxHp, _currentHp;
    [SerializeField] private Text _currentText;

    private void Start()
    {
        _currentHp = _maxHp;
        _currentText.text = "HP = " + _currentHp;
    }

    public void TakeDamage(float damage)
    {
        _currentHp -= damage;

        _currentText.text = "HP = " + _currentHp;
        if (_currentHp <= 0){
            Debug.Log("аНЦДЮМ кнннннннннннннннннннннну");
            _currentText.text = "аНЦДЮМ кнннннннннннннннннннннну" + _currentHp;
        }
    }
}
