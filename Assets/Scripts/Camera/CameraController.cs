using UnityEngine;

public class CameraController : MonoBehaviour
{
    // private Transform target;
    public PlayerStatus ps;
    public GameConstants gc;

    void Start()
    {
        // target = PlayerMovement.instance.gameObject.transform;
    }
    private void LateUpdate()
    {
        if (ps.position == null)
            return;

        Vector3 desiredPosition = new Vector3(
            ps.position.x + gc.cameraOffset.x,
            ps.position.y + gc.cameraOffset.y,
            -10f
        );

        Vector3 smoothedPosition = Vector3.Lerp(
            transform.position,
            desiredPosition,
            gc.cameraSmoothSpeed * Time.deltaTime
        );

        transform.position = smoothedPosition;
    }
}
