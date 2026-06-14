using UnityEngine;

public class MobileUI : MonoBehaviour
{
    public GameObject setasMobile;

    void Start()
    {
#if UNITY_ANDROID || UNITY_IOS
        setasMobile.SetActive(true);
#else
        setasMobile.SetActive(false);
#endif
    }
}