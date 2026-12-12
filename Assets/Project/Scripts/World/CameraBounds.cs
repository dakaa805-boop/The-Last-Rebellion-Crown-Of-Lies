
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraBounds : MonoBehaviour
{
    [SerializeField] private BoxCollider2D bounds;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    public Vector3 ClampPosition(Vector3 position)
    {
        if (bounds == null)
            return position;

        Bounds area = bounds.bounds;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float minX = area.min.x + halfWidth;
        float maxX = area.max.x - halfWidth;
        float minY = area.min.y + halfHeight;
        float maxY = area.max.y - halfHeight;

        position.x = minX > maxX
            ? area.center.x
            : Mathf.Clamp(position.x, minX, maxX);

        position.y = minY > maxY
            ? area.center.y
            : Mathf.Clamp(position.y, minY, maxY);

        return position;
    }
}
