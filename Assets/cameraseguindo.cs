using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float smooth = 5f;

    public float minX, maxX;
    public float minY, maxY;

    void LateUpdate()
    {
        if (player == null) return;

        float x = Mathf.Clamp(player.position.x, minX, maxX);
        float y = Mathf.Clamp(player.position.y, minY, maxY);

        Vector3 target = new Vector3(x, y, -10f);

        transform.position = Vector3.Lerp(transform.position, target, smooth * Time.deltaTime);
    }
}