using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class ScreenshotManager : MonoBehaviour
{
    [Header("UI")]
    public Button screenshotButton;
    public GameObject feedbackPopup;   // “Saved!” text or icon

    private string saveFolder;

    void Start()
    {
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.ExternalStorageWrite))
            Permission.RequestUserPermission(Permission.ExternalStorageWrite);
#endif

        SetupSaveFolder();

        if (screenshotButton != null)
            screenshotButton.onClick.AddListener(TakeScreenshot);
    }

    void SetupSaveFolder()
    {
#if UNITY_ANDROID
        saveFolder = Path.Combine("/storage/emulated/0/Pictures", "BridgetFaceFilters");
#else
        saveFolder = Path.Combine(Application.persistentDataPath, "BridgetFaceFilters");
#endif

        if (!Directory.Exists(saveFolder))
            Directory.CreateDirectory(saveFolder);
    }

    public void TakeScreenshot()
    {
        StartCoroutine(CaptureRoutine());
    }

    IEnumerator CaptureRoutine()
    {
        yield return new WaitForEndOfFrame();

        Texture2D shot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        shot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        shot.Apply();

        string fileName = "Bridget_AR_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
        string fullPath = Path.Combine(saveFolder, fileName);

        File.WriteAllBytes(fullPath, shot.EncodeToPNG());
        Destroy(shot);

        Debug.Log("Screenshot saved: " + fullPath);

#if UNITY_ANDROID
        using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using (AndroidJavaClass scanner = new AndroidJavaClass("android.media.MediaScannerConnection"))
            {
                scanner.CallStatic("scanFile", activity, new string[] { fullPath }, null, null);
            }
        }
#endif

        if (feedbackPopup != null)
        {
            feedbackPopup.SetActive(true);
            yield return new WaitForSeconds(1.2f);
            feedbackPopup.SetActive(false);
        }
    }
}
