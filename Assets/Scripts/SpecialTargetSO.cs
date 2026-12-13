using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Special Target", menuName = "Targets/Special Target")]
public class SpecialTargetSO : TargetSO
{
    public string targetName;
    public List<Sprite> targetFront = new List<Sprite>();
    public List<Sprite> targetMiddle = new List<Sprite>();
    public List<Sprite> targetBack = new List<Sprite>();
    private Item itemNeeded;
}
