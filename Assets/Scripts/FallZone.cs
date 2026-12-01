
using UnityEngine;
using UnityEngine.SceneManagement;

public class FallZone : MonoBehaviour
{
    private bool restarting = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (restarting) return;

        if (other.CompareTag("RedPlayer") ||
            other.CompareTag("BluePlayer"))
        {
            restarting = true;

            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}
