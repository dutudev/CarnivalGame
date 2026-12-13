using System.Collections.Generic;
using UnityEngine;

public class TargetManager : MonoBehaviour
{
    [SerializeField] 
    private List<GameObject> targets = new List<GameObject>();

    private float _layer1Cooldown, _layer2Cooldown, _layer3Cooldown; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _layer1Cooldown = Random.Range(0.5f, 3f);
        _layer2Cooldown = Random.Range(0.5f, 3f);
        _layer3Cooldown = Random.Range(0.5f, 3f);
    }

    // Update is called once per frame
    void Update()
    {
        if (_layer1Cooldown <= 0)
        {
            _layer1Cooldown = Random.Range(3f, 7f);
            var targ = Instantiate(targets[Random.Range(0, targets.Count)], new Vector3(-8.951f, -1.812f, 0f), Quaternion.identity);
            targ.GetComponentInChildren<Target>().Init(true, 0, Random.Range(0, 2) == 0);
        }
        if (_layer2Cooldown <= 0)
        {
            _layer2Cooldown = Random.Range(3f, 7f);
            var targ2 = Instantiate(targets[Random.Range(0, targets.Count)], new Vector3(8.951f, -0.903f, 0f), Quaternion.identity);
            targ2.GetComponentInChildren<Target>().Init(false, 1, Random.Range(0, 2) == 0);
            //spawn here
        }
        if (_layer3Cooldown <= 0)
        {
            _layer3Cooldown = Random.Range(3f, 7f);
            var targ3 = Instantiate(targets[Random.Range(0, targets.Count)], new Vector3(-8.951f, -0.03f, 0f), Quaternion.identity);
            targ3.GetComponentInChildren<Target>().Init(true, 2, Random.Range(0, 2) == 0);
            //spawn here
        }

        _layer1Cooldown -= Time.deltaTime;
        _layer2Cooldown -= Time.deltaTime;
        _layer3Cooldown -= Time.deltaTime;
    }
}
