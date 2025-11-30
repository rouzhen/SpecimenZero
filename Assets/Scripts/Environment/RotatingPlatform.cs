using UnityEngine;
using System.Collections;

public class RotatingPlatform : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float stepAngle = 45f;     
    public float waitTime = 1f;        
    public float rotateSpeed = 200f;  
    private bool isRotating = false;
    private float targetAngle;

    void Start()
    {
        targetAngle = transform.eulerAngles.z;
        StartCoroutine(RotateStepLoop());
    }

    IEnumerator RotateStepLoop()
    {
        while (true)
        {
            // 1) Calculate the next angle (clockwise = negative Z rotation)
            targetAngle -= stepAngle;

            // 2) Rotate smoothly toward the target angle
            yield return StartCoroutine(RotateToAngle(targetAngle));

            // 3) Wait before the next rotation
            yield return new WaitForSeconds(waitTime);
        }
    }

    IEnumerator RotateToAngle(float angle)
    {
        while (Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, angle)) > 0.1f)
        {
            float newZ = Mathf.MoveTowardsAngle(
                transform.eulerAngles.z,
                angle,
                rotateSpeed * Time.deltaTime
            );

            transform.rotation = Quaternion.Euler(0, 0, newZ);
            yield return null;
        }
    }
}
