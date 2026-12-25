using UnityEngine;
using UnityEngine.UI;

public class HealthText : MonoBehaviour
{
    [SerializeField] private Text _text;

    public void SetValue(float value)
    {
        if (_text == null)
            return;

        _text.text = $"{Mathf.Ceil(value * 100)}/100";
    }
}
