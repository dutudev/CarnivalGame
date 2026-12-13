using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] 
    private TMP_Text distanceText, timerText;
    [SerializeField] 
    private RectTransform triangle;
    public static UIManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    private void OnDestroy()
    {
        instance = null;
    }

    public void ChangeDistance(int index)
    {
        LeanTween.cancel(triangle);
        LeanTween.cancel(distanceText.gameObject);
        distanceText.gameObject.transform.localScale = 1.1f * Vector3.one;
        LeanTween.scale(distanceText.gameObject, Vector3.one, .5f).setEaseOutExpo();
        switch (index)
        {
            case 0:
                distanceText.text = "Distance: Near";
                LeanTween.moveX(triangle, -158f, 0.5f * Mathf.Abs(-158f - triangle.localPosition.x) / 158f).setEaseOutExpo();
                break;
            case 1:
                distanceText.text = "Distance: Mid";
                LeanTween.moveX(triangle, -0f, 0.5f * Mathf.Abs(triangle.localPosition.x) / 158f).setEaseOutExpo();
                break;
            case 2:
                distanceText.text = "Distance: Far";
                LeanTween.moveX(triangle, 158f, 0.5f * Mathf.Abs(158f - triangle.localPosition.x) / 158f).setEaseOutExpo();
                break;
        }
    }

    public void UpdateTimer(float time)
    {
        
        timerText.text = Mathf.RoundToInt(time).ToString();
    }
}
