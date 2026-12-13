using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    public Image image;
    public float transitionDuration = 1f;

    private bool isTransitioning = false;

    private void Start()
    {
        StartCoroutine(FadeOut());
    }

    
    public void LoadSceneButton(string sceneName)
    {
        if (!isTransitioning)
        {
            StartCoroutine(Fader(sceneName, transitionDuration));
        }
    }

    private IEnumerator Fader(string sceneName, float duration)
    {
        isTransitioning = true;
        image.raycastTarget = true; 

        float t = 0;
        Color c = image.color;

        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Clamp01(t / duration);
            image.color = c;
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeOut()
    {
        image.raycastTarget = true;
        float t = 0;
        Color c = image.color;

        while (t < transitionDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Clamp01(1f - (t / transitionDuration));
            image.color = c;
            yield return null;
        }

        image.raycastTarget = false; 
    }
}
