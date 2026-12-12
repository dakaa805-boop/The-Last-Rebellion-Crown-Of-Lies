
using System.Collections;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Settings")]
    [SerializeField] private float smoothSpeed = 8f;

    private Vector3 followPosition;
    private Vector3 shakeOffset;
    private CameraBounds cameraBounds;

    private void Awake()
    {
        followPosition = transform.position;
        cameraBounds = GetComponent<CameraBounds>();
    }

    private IEnumerator Start()
    {
        while (target == null)
        {
            GameObject player =
                GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                target = player.transform;
                Debug.Log("Camera Follow: Player ditemukan!");
                break;
            }

            yield return null;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = new Vector3(
            target.position.x,
            target.position.y,
            transform.position.z
        );

        followPosition = Vector3.Lerp(
            followPosition,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        Vector3 finalPosition = followPosition + shakeOffset;

        if (cameraBounds != null)
        {
            finalPosition =
                cameraBounds.ClampPosition(finalPosition);
        }

        transform.position = finalPosition;
    }

    public void SetShakeOffset(Vector3 offset)
    {
        shakeOffset = offset;
    }
}
