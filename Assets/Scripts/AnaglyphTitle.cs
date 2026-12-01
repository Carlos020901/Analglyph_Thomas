
using UnityEngine;

public class AnaglyphTitle : MonoBehaviour
{
    public RectTransform redTitle;
    public RectTransform cyanTitle;

    public float offset = 5f;
    public float speed = 2f;

    private Vector2 redStartPosition;
    private Vector2 cyanStartPosition;

    void Start()
    {
        redStartPosition = redTitle.anchoredPosition;
        cyanStartPosition = cyanTitle.anchoredPosition;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time * speed) * offset;

        redTitle.anchoredPosition =
            redStartPosition + new Vector2(-movement, 0);

        cyanTitle.anchoredPosition =
            cyanStartPosition + new Vector2(movement, 0);
    }
}
