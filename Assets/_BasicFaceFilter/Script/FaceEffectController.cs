using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARFace))]
public class FaceEffectController : MonoBehaviour
{
    [SerializeField] private GameObject maskMesh;       // e.g. Props_HiHat
    [SerializeField] private GameObject crazyEyes;      // e.g. Props_CrazyEyes
    [SerializeField] private GameObject goblinEars;     // e.g. Props_GoblinEars
    [SerializeField] private ParticleSystem faceParticles;

    private ARFace arFace;

    void Awake()
    {
        arFace = GetComponent<ARFace>();
    }

    void OnEnable()
    {
        arFace.updated += OnFaceUpdated;
    }

    void OnDisable()
    {
        arFace.updated -= OnFaceUpdated;
    }

    void OnFaceUpdated(ARFaceUpdatedEventArgs args)
    {
        UpdateEffects();
    }

    void UpdateEffects()
    {
        if (arFace.trackingState == UnityEngine.XR.ARSubsystems.TrackingState.Tracking)
        {
            // Show all props when face is detected
            if (maskMesh != null) maskMesh.SetActive(true);
            if (crazyEyes != null) crazyEyes.SetActive(true);
            if (goblinEars != null) goblinEars.SetActive(true);
            if (faceParticles != null && !faceParticles.isPlaying)
                faceParticles.Play();
        }
        else
        {
            // Hide when face is lost
            if (maskMesh != null) maskMesh.SetActive(false);
            if (crazyEyes != null) crazyEyes.SetActive(false);
            if (goblinEars != null) goblinEars.SetActive(false);
            if (faceParticles != null) faceParticles.Stop();
        }
    }
}