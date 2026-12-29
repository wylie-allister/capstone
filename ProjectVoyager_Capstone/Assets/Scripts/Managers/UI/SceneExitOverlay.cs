using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class SceneExitOverlay : MonoBehaviour
{
    [SerializeField] 
    private Image overlayImage;

    [SerializeField]
    private VideoPlayer videoPlayer;

    [SerializeField]
    private Canvas uiCanvas;

    public bool toggle = false;

    public bool hasFinished = false;

    void Start()
    {
        uiCanvas.enabled = false;
    }

    void Update()
    {
        if (toggle)
        {
            HandleSceneExitOverlay();
            toggle = false;
        }
    }

    void HandleSceneExitOverlay()
    {
        StartCoroutine(PlayVideoThenFade());
    }

    IEnumerator PlayVideoThenFade()
    {
        uiCanvas.enabled = true;
        videoPlayer.Play();

        yield return new WaitUntil(() => videoPlayer.isPlaying);
        yield return new WaitUntil(() => !videoPlayer.isPlaying);

        StartCoroutine(LerpOverlayColor(Color.black, 1.5f));
    }

    IEnumerator LerpOverlayColor(Color targColor, float duration)
    {
        Color startColor = overlayImage.color;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float transition = Mathf.Clamp01(elapsed / duration);

            overlayImage.color = Color.Lerp(startColor, targColor, transition);
            yield return null;
        }

        overlayImage.color = targColor;
        hasFinished = true;
    }
}