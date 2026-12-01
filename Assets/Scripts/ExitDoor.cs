
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    private bool redReached = false;
    private bool blueReached = false;
    private bool levelCompleted = false;

    public string nextLevelName = "Level02";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("RedPlayer"))
        {
            redReached = true;
            Debug.Log("Red player reached the door!");
        }

        if (other.CompareTag("BluePlayer"))
        {
            blueReached = true;
            Debug.Log("Blue player reached the door!");
        }

        CheckPlayers();
    }

    void CheckPlayers()
    {
        if (redReached && blueReached && !levelCompleted)
        {
            levelCompleted = true;
            SceneManager.LoadScene(nextLevelName);
        }
    }
}
