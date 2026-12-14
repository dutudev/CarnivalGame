using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField]
    private TargetSO _target;
    private bool _good;
    private SpriteRenderer _spriteRenderer;
    private bool _direction; // true-spre dreapta, false-stanga

    private int _layer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        Destroy(gameObject, 18);
    }

    public void Init(bool dir, int layer, bool good)
    {
        _good = good;
        _direction = dir;
        _layer = layer;
        switch (layer)
        {
            case 0:
                _spriteRenderer.sprite = (good) ? _target.targetFront[0] : _target.targetFront[1];
                if (_target is SpecialTargetSO)
                {
                    //idfk
                }
                _spriteRenderer.sortingOrder = 4;
                transform.parent.localScale = Vector3.one * 1.1f;
                break;
            case 1:
                _spriteRenderer.sprite = (good) ? _target.targetMiddle[0] : _target.targetMiddle[1];
                _spriteRenderer.sortingOrder = 2;
                transform.parent.localScale = Vector3.one;
                break;
            case 2:
                _spriteRenderer.sprite = (good) ? _target.targetBack[0] : _target.targetBack[1];
                _spriteRenderer.sortingOrder = 0;
                transform.parent.localScale = Vector3.one * 0.8f;
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        if (_direction)
        {
            transform.parent.localPosition = transform.parent.localPosition + new Vector3(((_layer == 0)?2f:1.5f)* Time.deltaTime, 0f, 0f);
        }
        else
        {
            transform.parent.localPosition = transform.parent.localPosition + new Vector3(-1.8f * Time.deltaTime, 0f, 0f);
        }
    }

    public int GetLayer()
    {
        return _layer;
    }

    public void Hit()
    {
        LeanTween.cancel(transform.parent.gameObject);
        LeanTween.scaleY(transform.parent.gameObject, 0, 0.6f).setEaseOutExpo();
        DefaultSystemRender.CheckLoadedSceneNext(this);
        Jester.instance.hititem(_good);

        Destroy(gameObject, 2);
    }
}
