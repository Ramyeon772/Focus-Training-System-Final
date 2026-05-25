using UnityEngine;

public class Exit : MonoBehaviour
{
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("게임 종료");
    }
}