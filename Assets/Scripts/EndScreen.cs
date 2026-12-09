using UnityEngine;

public class EndScreen : MonoBehaviour
{
    public void FreezeScreen()
    {
        Time.timeScale = 0f;
    }

    public void UnfreezeScreen()
    {
        Time.timeScale = 1f;
    }
}
