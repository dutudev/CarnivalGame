using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class PlayerController : MonoBehaviour
{
    [SerializeField] 
    private GameObject throwObject, throwPosition;
    [SerializeField] 
    private SpriteRenderer handSprite, itemSprite;
    [SerializeField] 
    private Sprite holdSprite, throwSprite;
    [SerializeField] 
    private float cooldown;
    [SerializeField] 
    private List<Item> items = new List<Item>();

    private int _currentLayer;
    private float _currentCooldown;
    private float _timer;
    private Item _currentItem;
    private Camera _camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _camera = GetComponent<Camera>();
        _timer = 65f;
        GetRandomItem();
    }

    private void GetRandomItem()
    {
        _currentItem = items[Random.Range(0, items.Count)];
        itemSprite.sprite = _currentItem.itemSprite;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && _currentCooldown <= 0)
        {
            _currentCooldown = cooldown;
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
            UIManager.instance.ChangeDistance(_currentLayer);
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
            UIManager.instance.ChangeDistance(_currentLayer);
        }

        if (_currentCooldown > 0)
        {
            _currentCooldown -= Time.deltaTime;

            if (_currentCooldown <= 0)
            {
                ChangeHandSprite(false, Vector2.zero);
            }
        }

        if (_timer > 0)
        {
            _timer -= Time.deltaTime;
            UIManager.instance.UpdateTimer(_timer);
            if (_timer <= 0)
            {
                if (Jester.instance.GetHP() < 3)
                {
                    SceneManager.LoadScene("Win");
                }
                else
                {
                    SceneManager.LoadScene("Lose");
                }
            }
        }
    }


    private void Throw()
    {
        Vector2 mousePos = _camera.ScreenToWorldPoint(Mouse.current.position.value);
        var currentThrow = Instantiate(throwObject, throwPosition.transform.position, Quaternion.identity);
        if (mousePos.x >= 7.7f && mousePos.y <= -1f)
        {
            currentThrow.GetComponent<Throwable>().Throw(mousePos, -1, _currentItem.itemSprite, _currentItem);
        }
        else
        {
            currentThrow.GetComponent<Throwable>().Throw(mousePos, _currentLayer, _currentItem.itemSprite, _currentItem);
        }
        
        ChangeHandSprite(true, mousePos);
    }

    private void ChangeHandSprite(bool thrown, Vector2 posThrown) // vec2 can be left empty
    {
        if (thrown)
        {
            handSprite.sprite = throwSprite;
            itemSprite.gameObject.SetActive(false);
            Vector2 dir = posThrown - new Vector2(handSprite.gameObject.transform.position.x, handSprite.gameObject.transform.position.y);
            LeanTween.cancel(handSprite.gameObject);
            LeanTween.rotateLocal(handSprite.gameObject, new Vector3(0, 0, Mathf.Clamp(Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 20f, -4, 8)), 0.4f).setEaseOutExpo();
        }
        else
        {
            handSprite.sprite = holdSprite;
            //change sprite of item
            GetRandomItem();
            itemSprite.sprite = _currentItem.itemSprite;
            itemSprite.gameObject.transform.localScale = 1.1f * Vector3.one;
            itemSprite.gameObject.SetActive(true);
            LeanTween.cancel(itemSprite.gameObject);
            LeanTween.scale(itemSprite.gameObject, Vector3.one, 0.4f).setEaseOutExpo();
            LeanTween.cancel(handSprite.gameObject);
            LeanTween.rotateLocal(handSprite.gameObject, new Vector3(0, 0, 0), 0.4f).setEaseOutExpo();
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
