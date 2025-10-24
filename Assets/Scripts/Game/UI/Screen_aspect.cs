using UnityEngine;

public class Screen_aspect : MonoBehaviour
{
    void Awake()
    {
        Camera.main.aspect = 9.0f / 16.0f;
    }
}
