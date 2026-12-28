using UnityEngine;
using UnityEngine.UI;

public class StoreCategoryFilter : MonoBehaviour
{
    [SerializeField] private Toggle allToggle;
    [SerializeField] private Toggle suppliesToggle;
    [SerializeField] private Toggle materialsToggle;
    [SerializeField] private ScrollRect scrollRect;
    
    private void OnEnable()
    {
        if (allToggle != null) allToggle.onValueChanged.AddListener(OnAllChanged);
        if (suppliesToggle != null) suppliesToggle.onValueChanged.AddListener(OnSuppliesChanged);
        if (materialsToggle != null) materialsToggle.onValueChanged.AddListener(OnMaterialsChanged);
        ApplyCurrentCategory();

    }

    private void OnDisable()
    {
        if (allToggle != null) allToggle.onValueChanged.RemoveListener(OnAllChanged);
        if (suppliesToggle != null) suppliesToggle.onValueChanged.RemoveListener(OnSuppliesChanged);
        if (materialsToggle != null) materialsToggle.onValueChanged.RemoveListener(OnMaterialsChanged);

    }

    private void OnAllChanged(bool isOn) { if (isOn) Show(true, true); }
    private void OnSuppliesChanged(bool isOn) { if (isOn) Show(true, false); }
    private void OnMaterialsChanged(bool isOn) { if (isOn) Show(false, true); }
    private void Show(bool showSupplies, bool showMaterials)
    {
        if (scrollRect == null || scrollRect.content == null) return;
        foreach (StoreItemCategory item in scrollRect.content.GetComponentsInChildren<StoreItemCategory>(true)) item.gameObject.SetActive(item.Category == StoreItemCategory.Kind.Supplies ? showSupplies : showMaterials);
        scrollRect.StopMovement();
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
        scrollRect.verticalNormalizedPosition = 1f;

    }

    private void ApplyCurrentCategory()
    {
        if (suppliesToggle != null && suppliesToggle.isOn) Show(true, false);
        else if (materialsToggle != null && materialsToggle.isOn) Show(false, true);
        else Show(true, true);

    }
}