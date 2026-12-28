using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorChange : MonoBehaviour
{

    [SerializeField] private Toggle toggle;
    [SerializeField] private TMP_Text text;
    [SerializeField] private Color selectColor;
    [SerializeField] private Color normalColor;

    private void OnEnable()
    {
        if (toggle == null) return;

        toggle.onValueChanged.AddListener(OnListen);

        OnListen(toggle.isOn);
    }

    private void OnDisable()
    {
        if (toggle == null) return;

        toggle.onValueChanged.RemoveListener(OnListen);
    }

    private void OnListen(bool isOn)
    {
        if (text == null) return;

        text.color = isOn ? selectColor : normalColor;
    }
}
