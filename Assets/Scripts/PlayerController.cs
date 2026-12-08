using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] 
    private GameObject throwObject, throwPosition;
    
    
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
    }


    private void Throw()
    {
        Vector2 mousePos = _camera.ScreenToWorldPoint(Mouse.current.position.value);
        var currentThrow = Instantiate(throwObject, throwPosition.transform.position, Quaternion.identity);
        currentThrow.transform.position = mousePos;
    }

    private void OnDrawGizmos()
    {
        //Debug.Log(Mouse.current.position.value);
        /*
        Vector2 mousePos = _camera.ScreenToWorldPoint(Mouse.current.position.value);
        Gizmos.DrawWireSphere(mousePos3, 2f);*/
    }
}
