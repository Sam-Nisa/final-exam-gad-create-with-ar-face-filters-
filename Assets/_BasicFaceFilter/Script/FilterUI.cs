using UnityEngine;
using TMPro;

public class FilterUI : MonoBehaviour
{
    [SerializeField] private FilterSwitcher filterSwitcher;
    [SerializeField] private TextMeshProUGUI filterNameText;

    public void OnNextButton()
    {
        filterSwitcher.NextFilter();
        UpdateLabel();
    }

    public void OnPreviousButton()
    {
        filterSwitcher.PreviousFilter();
        UpdateLabel();
    }

    void UpdateLabel()
    {
        if (filterNameText != null)
            filterNameText.text = filterSwitcher.GetCurrentName();
    }
}