using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] 
    private GameObject throwObject, throwPosition;
    [SerializeField] 
    private SpriteRenderer handSprite;
    [SerializeField] 
    private Sprite holdSprite, throwSprite;

    private int _currentLayer;
    private Camera _camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _camera = GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Throw();
        }

        if (Mouse.current.scroll.y.value > 0)
        {
            if (_currentLayer >= 2)
            {
                _currentLayer = 2;
            }
            else
            {
                ++_currentLayer;
            }
        }
        
        if (Mouse.current.scroll.y.value < 0)
        {
            if (_currentLayer <= 0)
            {
                _currentLayer = 0;
            }
            else
            {
                --_currentLayer;
            }
        }
    }


    private void Throw()
    {
        Vector2 mousePos = _camera.ScreenToWorldPoint(Mouse.current.position.value);
        var currentThrow = Instantiate(throwObject, throwPosition.transform.position, Quaternion.identity);
        currentThrow.GetComponent<Throwable>().Throw(mousePos, _currentLayer);
        
        ChangeHandSprite(true, mousePos);
    }

    private void ChangeHandSprite(bool thrown, Vector2 posThrown) // vec2 can be left empty
    {
        if (thrown)
        {
            handSprite.sprite = throwSprite;
            Vector2 dir = posThrown - new Vector2(handSprite.gameObject.transform.position.x, handSprite.gameObject.transform.position.y);
            LeanTween.cancel(handSprite.gameObject);
            LeanTween.rotateLocal(handSprite.gameObject, new Vector3(0, 0, Mathf.Clamp(Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 20f, -4, 8)), 0.4f).setEaseOutExpo();
        }
        else
        {
            
        }
    }

    private void OnDrawGizmos()
    {
        //Debug.Log(Mouse.current.position.value);
        /*
        Vector2 mousePos = _camera.ScreenToWorldPoint(Mouse.current.position.value);
        Gizmos.DrawWireSphere(mousePos3, 2f);*/
    }
}
