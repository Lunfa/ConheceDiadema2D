using System.Collections;
using UnityEngine;
using TMPro;

public class SistemaDeDialogo2 : MonoBehaviour
{
    public TextMeshProUGUI textoUI;

    public string[] dialogos;

    public float velocidadeTexto = 0.05f;

    private int index = 0;

    IEnumerator Start()
    {
        textoUI.text = "";

        foreach (char letra in dialogos[index])
        {
            textoUI.text += letra;
            yield return new WaitForSeconds(velocidadeTexto);
        }
    }
}