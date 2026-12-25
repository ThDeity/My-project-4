using UnityEngine;

public class ValueBar : MonoBehaviour
{
    [SerializeField] private Transform _lineBar;

    public void SetValue(float value)
    {
        if (_lineBar == null)
            return;

        value = Mathf.Clamp01(value);

        Vector3 scale = _lineBar.localScale;
        scale.x = value;

        _lineBar.localScale = scale;
    }
}