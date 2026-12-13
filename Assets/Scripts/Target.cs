using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField]
    private TargetSO _target;

    private bool _direction; // true-spre dreapta, false-stanga
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Init(TargetSO target, bool dir, int layer, bool good)
    {
        _direction = dir;
        _target = target;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
