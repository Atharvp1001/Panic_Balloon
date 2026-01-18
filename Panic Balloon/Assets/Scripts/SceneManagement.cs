using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagement : MonoBehaviour
{
    public void Replay()
    {
        // Reset time (important because of slow-mo)
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;

        // Reset global game-over state
        GameOver.isDead = false;

        // Reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
