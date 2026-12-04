using UnityEngine;

public class AndroidOnly : MonoBehaviour
{
    private void Awake()
    {
#if !ANDROID_BUILD
        gameObject.SetActive(false);
#endif
    }
}