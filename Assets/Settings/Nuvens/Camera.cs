using UnityEngine;

public class CameraSegue : MonoBehaviour
{
    public Transform jogador;

    void LateUpdate()
    {
        transform.position = new Vector3(jogador.position.x, transform.position.y, transform.position.z);
    }
}