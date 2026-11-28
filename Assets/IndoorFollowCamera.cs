
using UnityEngine;

public class IndoorFollowCamera : MonoBehaviour
{
    public Transform target;

    public float height = 12f;
    public float smoothness = 8f;

    private Vector3 velocity;

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPosition = new Vector3(
            target.position.x,
            target.position.y + height,
            target.position.z
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            1f / smoothness
        );

        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }
}
