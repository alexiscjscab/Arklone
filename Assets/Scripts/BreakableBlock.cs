using UnityEngine;

public enum BlockCategory
{
    Simple,
    Normal,
    Resistant
}

public class BreakableBlock : MonoBehaviour
{
    [SerializeField] private BlockCategory category;
    [SerializeField, Min(1)] private int hitPoints = 1;
    [SerializeField, Min(0)] private int scoreValue = 10;

    private int hitsRemaining;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    public BlockCategory Category => category;
    public int ScoreValue => scoreValue;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("BreakableBlock requires a SpriteRenderer.", this);
            enabled = false;
            return;
        }

        hitPoints = Mathf.Max(1, hitPoints);
        scoreValue = Mathf.Max(0, scoreValue);
        hitsRemaining = hitPoints;
        originalColor = spriteRenderer.color;
    }

    public bool TakeHit()
    {
        if (hitsRemaining <= 0)
        {
            return false;
        }

        hitsRemaining--;
        if (hitsRemaining == 0)
        {
            Destroy(gameObject);
            return true;
        }

        float damageRatio = 1f - (float)hitsRemaining / hitPoints;
        Color damageColor = Color.Lerp(originalColor, new Color(0.55f, 0.62f, 0.76f), damageRatio * 0.5f);
        spriteRenderer.color = damageColor;
        return false;
    }

    private void OnValidate()
    {
        hitPoints = Mathf.Max(1, hitPoints);
        scoreValue = Mathf.Max(0, scoreValue);
    }
}
