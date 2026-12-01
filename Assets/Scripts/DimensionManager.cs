using UnityEngine;
using UnityEngine.InputSystem;

public class DimensionManager : MonoBehaviour
{
    public Camera mainCamera;
    public AudioSource audioSource;
    public AudioClip switchSound;
    public GameObject redCharacter;
    public GameObject blueCharacter;
    

    public GameObject redPlatforms;
    public GameObject bluePlatforms;
    public GameObject sharedPlatforms;

    private bool isRed = true;
    private int backgroundIndex = 0;

    private Color[] backgroundColors =
    {
        new Color(1f, 0.1f, 0.1f),  // Red
        new Color(0f, 0.7f, 1f),    // Blue
        new Color(0.6f, 0.1f, 0.9f) // Purple
    };

    void Start()
    {
        SwitchDimension();
        ChangeBackground();
        audioSource.volume = 0.1f;
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            isRed = !isRed;

            if (audioSource != null && switchSound != null)
            {
                audioSource.PlayOneShot(switchSound);
            }
            else
            {
                Debug.Log("AudioSource or SwitchSound is missing!");
            }
            backgroundIndex = (backgroundIndex + 1) % 3;

            SwitchDimension();
            ChangeBackground();
        }
    }

    void SwitchDimension()
    {
        redCharacter.SetActive(isRed);
        blueCharacter.SetActive(!isRed);

        redPlatforms.SetActive(isRed);
        bluePlatforms.SetActive(!isRed);

        sharedPlatforms.SetActive(true);
    }

    void ChangeBackground()
    {
mainCamera.backgroundColor = backgroundColors[backgroundIndex];    }
}