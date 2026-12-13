using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Target", menuName = "Targets/Target")]
public class TargetSO : ScriptableObject
{
    public string targetName;
    public List<Sprite> targetFront = new List<Sprite>();
    public List<Sprite> targetMiddle = new List<Sprite>();
    public List<Sprite> targetBack = new List<Sprite>();
}
