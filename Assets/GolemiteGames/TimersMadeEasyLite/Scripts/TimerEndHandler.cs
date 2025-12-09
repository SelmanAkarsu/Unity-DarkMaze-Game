using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerEndHandler : MonoBehaviour
{
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
