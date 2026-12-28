using UnityEngine;
using TMPro;

public class StoreItemCategory : MonoBehaviour
{
    public enum Kind { Supplies, Materials }
    [SerializeField] private Kind category;
    public Kind Category => category;
    private void OnEnable()
    {
        Transform label = transform.Find("Txt_ItemCategory");
        if (label != null && label.TryGetComponent<TMP_Text>(out var categoryText)) categoryText.text = category == Kind.Supplies ? "补给品" : "素材";

    }
}