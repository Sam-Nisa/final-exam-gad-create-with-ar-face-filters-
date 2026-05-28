using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class FaceFilterSwitcher : MonoBehaviour
{
    // Names must match exactly your child object names in prefab
    private List<string> filterNames = new List<string>
    {
        "Props_CrazyEyes",
        "Props_GoblinEars",
        "FacePrefab",
        "Props_HiHat",
        "Props_CatNose",
        "Props_GrinningTeeth"
    };

    private int currentIndex = -1;
    private ARFaceManager faceManager;

    void Start()
    {
        faceManager = FindObjectOfType<ARFaceManager>();
        if (faceManager == null)
            Debug.LogError("ARFaceManager not found!");
        else
            Debug.Log("ARFaceManager found!");
    }

    // Get the spawned AR Default Face at runtime
    ARFace GetActiveFace()
    {
        if (faceManager == null) return null;
        foreach (ARFace face in faceManager.trackables)
            return face; // return first detected face
        return null;
    }

    void HideAll(ARFace face)
    {
        foreach (string name in filterNames)
        {
            Transform t = face.transform.Find(name);
            if (t != null) t.gameObject.SetActive(false);
        }
    }

    public void NextFilter()
    {
        ARFace face = GetActiveFace();
        if (face == null)
        {
            Debug.LogError("No face detected yet!");
            return;
        }

        // Hide current
        if (currentIndex >= 0)
        {
            Transform current = face.transform.Find(filterNames[currentIndex]);
            if (current != null) current.gameObject.SetActive(false);
        }

        currentIndex = (currentIndex + 1) % filterNames.Count;

        Transform next = face.transform.Find(filterNames[currentIndex]);
        if (next != null)
        {
            next.gameObject.SetActive(true);
            Debug.Log("Showing: " + filterNames[currentIndex]);
        }
        else
            Debug.LogError("Child not found: " + filterNames[currentIndex]);
    }

    public void PreviousFilter()
    {
        ARFace face = GetActiveFace();
        if (face == null)
        {
            Debug.LogError("No face detected yet!");
            return;
        }

        // Hide current
        if (currentIndex >= 0)
        {
            Transform current = face.transform.Find(filterNames[currentIndex]);
            if (current != null) current.gameObject.SetActive(false);
        }

        currentIndex = (currentIndex - 1 + filterNames.Count) % filterNames.Count;

        Transform prev = face.transform.Find(filterNames[currentIndex]);
        if (prev != null)
        {
            prev.gameObject.SetActive(true);
            Debug.Log("Showing: " + filterNames[currentIndex]);
        }
        else
            Debug.LogError("Child not found: " + filterNames[currentIndex]);
    }
}