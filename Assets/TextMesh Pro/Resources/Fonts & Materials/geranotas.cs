using UnityEngine;

public class GeradorNotas : MonoBehaviour
{
    public GameObject[] notas;

    void Start()
    {
        InvokeRepeating(
            nameof(CriarNota),
            0f,
            1f
        );
    }

    void CriarNota()
    {
        int indice =
            Random.Range(0, notas.Length);

        Vector3 pos = transform.position;

        pos.x += Random.Range(-2f, 2f);

        Instantiate(
            notas[indice],
            pos,
            Quaternion.identity
        );
    }
}