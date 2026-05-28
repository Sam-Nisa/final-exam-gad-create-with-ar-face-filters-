using UnityEngine;

public class FilterSwitcher : MonoBehaviour
{
    private GameObject[] allProps;
    private int currentIndex = 0;

    void Start()
    {
        // Find AR Default Face automatically
        GameObject arFace = GameObject.Find("AR Default Face");

        if (arFace == null)
        {
            Debug.LogError("AR Default Face not found!");
            return;
        }

        // Get all children as props
        allProps = new GameObject[arFace.transform.childCount];
        for (int i = 0; i < arFace.transform.childCount; i++)
        {
            allProps[i] = arFace.transform.GetChild(i).gameObject;
            allProps[i].SetActive(false);
        }

        if (allProps.Length > 0)
            allProps[0].SetActive(true);

        Debug.Log("Found " + allProps.Length + " props in AR Default Face");
    }

    public void NextFilter()
    {
        if (allProps == null || allProps.Length == 0) return;
        allProps[currentIndex].SetActive(false);
        currentIndex = (currentIndex + 1) % allProps.Length;
        allProps[currentIndex].SetActive(true);
        Debug.Log("Showing: " + allProps[currentIndex].name);
    }

    public void PreviousFilter()
    {
        if (allProps == null || allProps.Length == 0) return;
        allProps[currentIndex].SetActive(false);
        currentIndex = (currentIndex - 1 + allProps.Length) % allProps.Length;
        allProps[currentIndex].SetActive(true);
        Debug.Log("Showing: " + allProps[currentIndex].name);
    }

    public string GetCurrentName()
    {
        if (allProps == null || allProps.Length == 0) return "";
        return allProps[currentIndex].name;
    }
}