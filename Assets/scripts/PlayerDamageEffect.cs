using UnityEngine;

public class PlayerDamageEffect : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Color damageColor = Color.red;
    public float blinkDuration = 0.15f;
    private Color originalColor;
    private bool isBlinking = false;

    void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void Blink()
    {
        if (!isBlinking && spriteRenderer != null)
            StartCoroutine(BlinkRoutine());
    }

    System.Collections.IEnumerator BlinkRoutine()
    {
        isBlinking = true;
        spriteRenderer.color = damageColor;
        yield return new WaitForSeconds(blinkDuration);
        spriteRenderer.color = originalColor;
        isBlinking = false;
    }
}
