using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Throwable : MonoBehaviour
{
    //have an so here for object data
    
    [SerializeField] 
    private AnimationCurve curve;

    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidbody2D;
    private bool _hit = false;
    private int _layer;
    private float _progress = 0f, _timeToLive = 1f, _finalScale, _rotateSpeed;
    private Vector2 _targetPos, _initPos;
    private Item _item;
    private List<GameObject> _hitables = new List<GameObject>();

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    public void Throw(Vector2 targetPos, int layer, Sprite sprite, Item item)
    {
        _targetPos = targetPos;
        _item = item;
        _spriteRenderer.sprite = sprite;
        if (_targetPos.y <= -2.68f) _targetPos.y = -2.68f;
        if (_targetPos.y >= 1.4f) _targetPos.y = 1.4f;
        _layer = layer;
        _initPos = transform.position;
        float variation = Mathf.Abs(Mathf.Clamp(_initPos.x, -5.5f, 10f) - 4.5f) / 11f;
        switch (layer)
        {
            case -1:
                _timeToLive = 0.45f;
                _finalScale = 0.85f;
                break;
            case 0:
                _timeToLive = 0.45f;
                _finalScale = 0.8f;
                break;
            case 1:
                _timeToLive = 0.65f;
                _finalScale = 0.6f;
                break;
            case 2:
                _timeToLive = 0.85f;
                _finalScale = 0.4f;
                break;
        }

        _rotateSpeed = Random.Range(-360f, 360f);
        _timeToLive *= variation;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        _hitables.Add(other.gameObject);
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        _hitables.Remove(other.gameObject);
    }

    private void Update()
    {
        _progress += Time.deltaTime / _timeToLive;
        if (_progress >= 0.2f && _spriteRenderer.sortingOrder !=6 && _progress < 1)
        {
            _spriteRenderer.sortingOrder = 6;
        }
        _rigidbody2D.MovePosition(new Vector2(Mathf.LerpUnclamped(_initPos.x, _targetPos.x, _progress), Mathf.LerpUnclamped(_initPos.y, _targetPos.y, curve.Evaluate(_progress))));
        transform.localScale = Mathf.LerpUnclamped(1f, _finalScale, _progress) * Vector3.one;
        
        if(_progress >= 1 && !_hit)
        {
            _hit = true;

            for (int i = _hitables.Count - 1; i >= 0; i--)
            {
                var hitable = _hitables[i];
                var yo = hitable.GetComponent<Target>();
                if (_layer != -1)
                {
                    if (yo?.GetLayer() == _layer)
                    {
                        yo.Hit();
                    } 
                }
                else
                {
                    Jester.instance.Hit(_item);
                }
                
            }
            
            switch (_layer)
            {
                case -1:
                    _spriteRenderer.sortingOrder = 16;
                    break;
                case 0:
                    _spriteRenderer.sortingOrder = 3;
                    break;
                case 1:
                    _spriteRenderer.sortingOrder = 1;
                    break;
                case 2:
                    _spriteRenderer.sortingOrder = -1;
                    break;
            }
        }

        transform.localRotation =
            Quaternion.Euler(0f, 0f, transform.localRotation.eulerAngles.z + _rotateSpeed * Time.deltaTime);

        if (_progress >= 3f)
        {
            Destroy(gameObject);
        }
    }
}
