using UnityEngine;

public class SpawnDeChunk : MonoBehaviour
{
    public GameObject proximoChunk;
    public Transform pontoDeSpawn;

    private bool jaSpawnou = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!jaSpawnou && other.CompareTag("Player"))
        {
            Instantiate(proximoChunk, pontoDeSpawn.position, Quaternion.identity);
            jaSpawnou = true;
        }
    }
}