using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SceneManager : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField] private float duration = 0.5f;

    private bool isChanging;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        Color color = fadeImage.color;
        color.a = 0f;
        fadeImage.color = color;
    }

    public void ChangeScene(string sceneName)
    {
        if (isChanging) return;
        if (string.IsNullOrEmpty(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName)) return;

        isChanging = true;
        fadeImage.raycastTarget = true;

        fadeImage.DOFade(1f, duration).SetEase(Ease.InCubic)
            .OnComplete(() =>
            {
                AsyncOperation load = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
                if (load == null)
                {
                    FadeIn();
                    return;
                }

                load.completed += _ => FadeIn();
            });
    }

    private void FadeIn()
    {
        fadeImage.DOFade(0f, duration).SetEase(Ease.OutCubic)
            .OnComplete(() =>
            {
                fadeImage.raycastTarget = false;
                isChanging = false;
            });
    }
}
