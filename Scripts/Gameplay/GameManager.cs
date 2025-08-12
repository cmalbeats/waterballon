using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager I;

    void Awake()
    {
        if (I == null) I = this; else Destroy(gameObject);
    }
}
