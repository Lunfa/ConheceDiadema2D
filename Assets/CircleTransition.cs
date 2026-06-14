using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class CircleTransition : MonoBehaviour
{
    public RectTransform circle;

    public float velocidade = 2000f;

    public void TrocarCena(string nomeCena)
    {
        StartCoroutine(Animacao(nomeCena));
    }

    IEnumerator Animacao(string nomeCena)
    {
        while (circle.sizeDelta.x < 3000)
        {
            circle.sizeDelta += Vector2.one * velocidade * Time.deltaTime;

            yield return null;
        }

        SceneManager.LoadScene(nomeCena);
    }
}