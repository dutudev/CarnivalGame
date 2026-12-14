using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Jester : MonoBehaviour
{
    [SerializeField]
    private List<Sprite> jesters;
    [SerializeField] 
    private List<Item> hitable;

    private int _hp;
    private Vector3 _initpos;
    private SpriteRenderer _spriteRenderer;
    public static Jester instance { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _initpos = transform.localPosition;
        _hp = 3;
    }


    public void Hit(Item item)
    {
        if (hitable.Contains(item))
        {
            _hp--;
            _hp = Mathf.Clamp(_hp, 0, jesters.Count - 1);
            SoundManager.PlaySound(SoundType.JESTERHITGOOD1);
        }
        else
        {
            _hp++;
            _hp = Mathf.Clamp(_hp, 0, jesters.Count - 1);
            SoundManager.PlaySound(SoundType.JESTERHITBAD);
        }
        UpdateJester();
    }

    public void hititem(bool ok)
    {
        if (!ok)
        {
            _hp--;
            _hp = Mathf.Clamp(_hp, 0, jesters.Count - 1);
            SoundManager.PlayRandomGood();
        }
        else
        {
            _hp++;
            _hp = Mathf.Clamp(_hp, 0, jesters.Count - 1);
            SoundManager.PlayRandomBad();
            UpdateJester();
        }
    }
    void UpdateJester()
    {
        LeanTween.cancel(gameObject);
        gameObject.transform.localScale = 1.1f * Vector3.one;
        _spriteRenderer.sprite = jesters[_hp];
        LeanTween.scale(gameObject, Vector3.one, 0.5f).setEaseOutExpo();
    }
    // Update is called once per frame
    void Update()
    {
        transform.localPosition = _initpos + Mathf.Sin(Time.time * 2f) * 0.3f * transform.TransformDirection(Vector3.up);
    }

    public int GetHP()
    {
        return _hp;
    }
}
