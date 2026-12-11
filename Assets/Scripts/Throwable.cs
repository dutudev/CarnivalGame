using UnityEngine;

public class Throwable : MonoBehaviour
{
    //have an so here for object data

    [SerializeField] 
    private float timeTol1, timetol2, timetol3;
    //private AnimationCurve animCurveY;

    private bool hitl1 = false, hitl2 = false, hitl3 = false;
    
    private Vector2 _targetPos;

    private void Throw(Vector2 targetPos)
    {
        _targetPos = targetPos;
    }

    private void Update()
    {
        
    }
}
