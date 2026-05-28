using UnityEngine;
using UnityEngine.UI;

public class FilterButtonController : MonoBehaviour
{
    public Button nextButton;
    public Button prevButton;

    void Start()
    {
        if (nextButton == null) Debug.LogError("Next Button is NULL!");
        if (prevButton == null) Debug.LogError("Prev Button is NULL!");

        nextButton.onClick.AddListener(() =>
        {
            Debug.Log("Next button clicked!");
            FaceFilterSwitcher f = FindObjectOfType<FaceFilterSwitcher>();
            if (f == null)
                Debug.LogError("FaceFilterSwitcher NOT FOUND! Is script on AR Default Face prefab?");
            else
            {
                Debug.Log("Found switcher! Calling NextFilter");
                f.NextFilter();
            }
        });

        prevButton.onClick.AddListener(() =>
        {
            Debug.Log("Prev button clicked!");
            FaceFilterSwitcher f = FindObjectOfType<FaceFilterSwitcher>();
            if (f == null)
                Debug.LogError("FaceFilterSwitcher NOT FOUND!");
            else
                f.PreviousFilter();
        });
    }
}