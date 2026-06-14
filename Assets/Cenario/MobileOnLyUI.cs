using UnityEngine;

public class MobileOnlyUI : MonoBehaviour
{
    void Start()
    {
        if (Application.isMobilePlatform)
        {
            gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}