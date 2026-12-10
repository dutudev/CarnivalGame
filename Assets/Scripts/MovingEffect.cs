using UnityEngine;
using UnityEngine.UI;
public class MovingEffect : MonoBehaviour
{
    public RawImage wall;
    public float y;
    public float x;
    void Update()
    {
        wall.uvRect = new Rect(wall.uvRect.position + new Vector2(x, y) * Time.deltaTime, wall.uvRect.size);
    }
}
