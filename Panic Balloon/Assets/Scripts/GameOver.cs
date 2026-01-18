using UnityEngine;
using System.Collections;

public class GameOver : MonoBehaviour
{
    Animator animator;
    public static bool isDead = false;

    [Header("Pause Targets")]
    public MonoBehaviour[] scriptsToDisable;
    public Rigidbody2D[] rigidbodiesToFreeze;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;      
    public ScoreManager scoreManager;     

    private void Awake()
    {
        animator = GetComponent<Animator>();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false); // make sure it's hidden at start
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bird") || collision.CompareTag("Leaf"))
        {
            Pop();
        }
    }

    #region GameOver
    public void Pop()
    {
        if (isDead) return;
        isDead = true;

        PauseGame();

        animator.SetTrigger("Pop");
        Debug.Log("You Died");

        if (scoreManager != null)
            scoreManager.UpdateHighScore();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        StartCoroutine(SlowMotion());
    }
    #endregion

    #region SlowMo
    IEnumerator SlowMotion()
    {
        Time.timeScale = 0.25f;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        yield return new WaitForSecondsRealtime(0.5f);

        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }
    #endregion

    #region Pause
    void PauseGame()
    {
        foreach (var script in scriptsToDisable)
        {
            if (script != null)
                script.enabled = false;
        }

        foreach (var rb in rigidbodiesToFreeze)
        {
            if (rb != null)
                rb.simulated = false;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;
    }
    #endregion
}
