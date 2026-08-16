using UnityEngine;

public class Rotate
{
    private Rigidbody2D _rigidBody;
    private MyMath _math;
    private float _targetAngle;
    public Rotate(Rigidbody2D rigidbody2D, MyMath myMath)
    {
        _rigidBody = rigidbody2D;
        _math = myMath;
    }

    public void RotationWithConstSpeed( Vector2 targetPosition, float offset, float speed)
    {
        Vector2 direction = _math.FindDirection(_rigidBody.position, targetPosition);
        _targetAngle = _math.FindAngle(direction, offset);
        float rotationAngle = Mathf.MoveTowardsAngle(_rigidBody.rotation, _targetAngle, speed * Time.fixedDeltaTime);
        _rigidBody.MoveRotation(rotationAngle);
    }
    public bool IsLookAt(float angleThreshold)
    {
        float angleDifference = Mathf.Abs(Mathf.DeltaAngle(_rigidBody.rotation, _targetAngle));
        return angleDifference <= angleThreshold;
    }
}