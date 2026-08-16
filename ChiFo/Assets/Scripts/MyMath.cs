using UnityEngine;

public class MyMath
{
    public Vector2 FindDirection(Vector2 position, Vector2 target) => target - position;
    public float FindAngle(Vector2 direction, float offset) => Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + offset;
}