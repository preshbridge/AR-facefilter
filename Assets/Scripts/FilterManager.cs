using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class FilterManager : MonoBehaviour
{
    [Header("AR Face System")]
    public ARFaceManager faceManager;

    [Header("Face Filter Materials")]
    public Material maskFilter;    // was filterOne
    public Material lashFilter;    // was filterTwo
    public Material dotsFilter;    // was filterThree

    private Material activeFilter;

    void OnEnable()
    {
        if (faceManager != null)
            faceManager.facesChanged += OnFacesUpdated;
    }

    void OnDisable()
    {
        if (faceManager != null)
            faceManager.facesChanged -= OnFacesUpdated;
    }

    void OnFacesUpdated(ARFacesChangedEventArgs args)
    {
        if (activeFilter == null)
            return;

        foreach (ARFace face in args.added)
        {
            ApplyMaterial(face, activeFilter);
        }
    }

    // ---------- UI BUTTONS ----------

    public void UseMask()
    {
        SetFilter(maskFilter);
    }

    public void UseLash()
    {
        SetFilter(lashFilter);
    }

    public void UseDots()
    {
        SetFilter(dotsFilter);
    }

    public void ClearFilter()
    {
        activeFilter = null;

        foreach (ARFace face in faceManager.trackables)
        {
            ResetFace(face);
        }
    }

    // ---------- CORE LOGIC ----------

    void SetFilter(Material mat)
    {
        activeFilter = mat;

        foreach (ARFace face in faceManager.trackables)
        {
            ApplyMaterial(face, mat);
        }
    }

    void ApplyMaterial(ARFace face, Material mat)
    {
        MeshRenderer renderer = face.GetComponent<MeshRenderer>();
        if (renderer != null)
            renderer.material = mat;
    }

    void ResetFace(ARFace face)
    {
        if (faceManager.facePrefab == null) return;

        MeshRenderer renderer = face.GetComponent<MeshRenderer>();
        MeshRenderer defaultRenderer = faceManager.facePrefab.GetComponent<MeshRenderer>();

        if (renderer != null && defaultRenderer != null)
            renderer.material = defaultRenderer.sharedMaterial;
    }
}
