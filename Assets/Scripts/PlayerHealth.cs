using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int playerHealth = 10;
    [SerializeField] GameObject gameOver;
    bool isGameOver = false;


    void Update()
    {
        if (playerHealth <= 0)
        {
            GameOver();
        }

        if (isGameOver)
        {
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void TakeDamage(int amount)
    {
        playerHealth -= amount;
        Debug.Log(playerHealth);
    }

    private void GameOver()
    {
        isGameOver = true;
        gameOver.SetActive(true);
    }

}
