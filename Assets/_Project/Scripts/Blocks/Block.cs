
using UnityEngine;

public enum BlockColor
{
    Red,
    Blue,
    Green,
    Yellow,
    Purple,
    Orange
}

public enum MoveAxis
{
    Horizontal,
    Vertical
}

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class Block : MonoBehaviour
{
    [Header("Block Information")]
    public int blockId;

    public BlockColor colorType;

    public Vector2Int origin;

    public Vector2Int size = Vector2Int.one;

    public MoveAxis moveAxis = MoveAxis.Horizontal;

    [Header("Block State")]
    public bool isFrozen;

    public bool isMovable = true;

    private SpriteRenderer spriteRenderer;

    public bool CanMove => isMovable && !isFrozen;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(
        int id,
        BlockColor color,
        Vector2Int startPosition,
        Vector2Int blockSize,
        MoveAxis axis,
        bool frozen = false)
    {
        blockId = id;
        colorType = color;
        origin = startPosition;
        size = blockSize;
        moveAxis = axis;

        isFrozen = frozen;
        isMovable = !frozen;

        UpdateColor();
        UpdateVisualSize();
    }

    public void UpdateColor()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.color = colorType switch
        {
            BlockColor.Red => new Color(0.95f, 0.30f, 0.35f),
            BlockColor.Blue => new Color(0.25f, 0.60f, 0.95f),
            BlockColor.Green => new Color(0.25f, 0.80f, 0.55f),
            BlockColor.Yellow => new Color(1f, 0.80f, 0.25f),
            BlockColor.Purple => new Color(0.65f, 0.40f, 0.90f),
            BlockColor.Orange => new Color(1f, 0.50f, 0.20f),
            _ => Color.white
        };
    }

    public void UpdateVisualSize()
    {
        transform.localScale = new Vector3(
            size.x * 0.85f - 0.06f,
            size.y * 0.85f - 0.06f,
            1f
        );
    }

    public void SetFrozen(bool frozen)
    {
        isFrozen = frozen;
        isMovable = !frozen;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = frozen
                ? Color.Lerp(GetBlockColor(), Color.white, 0.45f)
                : GetBlockColor();
        }
    }

    private Color GetBlockColor()
    {
        return colorType switch
        {
            BlockColor.Red => new Color(0.95f, 0.30f, 0.35f),
            BlockColor.Blue => new Color(0.25f, 0.60f, 0.95f),
            BlockColor.Green => new Color(0.25f, 0.80f, 0.55f),
            BlockColor.Yellow => new Color(1f, 0.80f, 0.25f),
            BlockColor.Purple => new Color(0.65f, 0.40f, 0.90f),
            BlockColor.Orange => new Color(1f, 0.50f, 0.20f),
            _ => Color.white
        };
    }
}
