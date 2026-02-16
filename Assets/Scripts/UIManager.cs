using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public RectTransform mainPanel;

    [Header("Bounce Animation")]
    public float bounceDuration = 0.4f;
    public float bounceScale = 1.2f;

    private bool isTransitioning = false;

    void Start()
    {
        if (mainPanel != null)
            mainPanel.localScale = Vector3.one;
    }

    // -------- BUTTON FUNCTIONS --------

    public void PlayButton()
    {
        LoadSceneWithBounce("ARScene");
    }

    public void InfoButton()
    {
        LoadSceneWithBounce("InfoScene");
    }

    public void BackButton()
    {
        LoadSceneWithBounce("HomeScene");
    }

    // -------- CORE LOGIC --------

    void LoadSceneWithBounce(string sceneName)
    {
        if (!isTransitioning)
            StartCoroutine(BounceAndLoad(sceneName));
    }

    IEnumerator BounceAndLoad(string sceneName)
    {
        isTransitioning = true;

        float t = 0f;
        Vector3 startScale = mainPanel.localScale;
        Vector3 targetScale = Vector3.one * bounceScale;

        // Bounce up
        while (t < bounceDuration / 2f)
        {
            t += Time.deltaTime;
            mainPanel.localScale = Vector3.Lerp(startScale, targetScale, t / (bounceDuration / 2f));
            yield return null;
        }

        // Bounce down
        t = 0f;
        while (t < bounceDuration / 2f)
        {
            t += Time.deltaTime;
            mainPanel.localScale = Vector3.Lerp(targetScale, Vector3.one, t / (bounceDuration / 2f));
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }
}
