
using UnityEngine;

public class AnaglyphEffect : MonoBehaviour
{
    public SpriteRenderer originalSprite;

    public float offset = 0.04f;

    public Color redColor = Color.red;
    public Color blueColor = Color.cyan;

    private SpriteRenderer redSprite;
    private SpriteRenderer blueSprite;

    void Start()
    {
        if (originalSprite == null)
            originalSprite = GetComponent<SpriteRenderer>();

        if (originalSprite == null)
        {
            Debug.LogError("No SpriteRenderer found!");
            enabled = false;
            return;
        }

        redSprite = CreateCopy("Red Copy", -offset, redColor);
        blueSprite = CreateCopy("Blue Copy", offset, blueColor);

        originalSprite.enabled = false;
    }

    SpriteRenderer CreateCopy(string objectName, float xOffset, Color tint)
    {
        GameObject copy = new GameObject(objectName);
        copy.transform.SetParent(transform, false);
        copy.transform.localPosition = new Vector3(xOffset, 0, 0);

        SpriteRenderer sr = copy.AddComponent<SpriteRenderer>();

        sr.sprite = originalSprite.sprite;
        sr.color = tint;
        sr.sortingLayerID = originalSprite.sortingLayerID;
        sr.sortingOrder = originalSprite.sortingOrder;

        return sr;
    }

    void LateUpdate()
    {
        if (originalSprite == null) return;

        redSprite.sprite = originalSprite.sprite;
        blueSprite.sprite = originalSprite.sprite;

        redSprite.flipX = originalSprite.flipX;
        blueSprite.flipX = originalSprite.flipX;
    }
}
