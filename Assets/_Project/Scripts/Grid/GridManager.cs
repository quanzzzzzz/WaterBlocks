
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int width = 6;
    [SerializeField] private int height = 6;
    [SerializeField] private float cellSize = 0.85f;
    [SerializeField] private float cellGap = 0.06f;

    [Header("Appearance")]
    [SerializeField] private Color cellColor =
        new Color(0.20f, 0.29f, 0.40f, 1f);

    [SerializeField] private int sortingOrder = 0;

    private Block[,] grid;
    private Sprite cellSprite;
    private Transform boardRoot;

    public int Width => width;
    public int Height => height;
    public float CellSize => cellSize;
    public float CellGap => cellGap;

    private void Awake()
    {
        GenerateGrid();
    }

    public void GenerateGrid()
    {
        ClearGrid();

        if (width <= 0 || height <= 0 ||
            cellSize <= 0f || cellGap < 0f ||
            cellGap >= cellSize)
        {
            Debug.LogError("Thông số Grid không hợp lệ!");
            return;
        }

        grid = new Block[width, height];

        GameObject root = new GameObject("BoardRoot");
        root.transform.SetParent(transform, false);
        boardRoot = root.transform;

        cellSprite = CreateWhiteSprite();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                CreateCell(new Vector2Int(x, y));
            }
        }

        Debug.Log($"Grid generated: {width} x {height}");
    }

    private void CreateCell(Vector2Int position)
    {
        GameObject cell = new GameObject(
            $"Cell_{position.x}_{position.y}"
        );

        cell.transform.SetParent(boardRoot, false);
        cell.transform.position = GridToWorld(position);

        SpriteRenderer sr = cell.AddComponent<SpriteRenderer>();
        sr.sprite = cellSprite;
        sr.color = cellColor;
        sr.sortingOrder = sortingOrder;

        float visualSize = cellSize - cellGap;

        cell.transform.localScale = new Vector3(
            visualSize,
            visualSize,
            1f
        );
    }

    public Vector3 GridToWorld(Vector2Int position)
    {
        float x = (position.x - (width - 1) / 2f) * cellSize;
        float y = (position.y - (height - 1) / 2f) * cellSize;

        return transform.TransformPoint(
            new Vector3(x, y, 0f)
        );
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        Vector3 local =
            transform.InverseTransformPoint(worldPosition);

        int x = Mathf.RoundToInt(
            local.x / cellSize + (width - 1) / 2f
        );

        int y = Mathf.RoundToInt(
            local.y / cellSize + (height - 1) / 2f
        );

        return new Vector2Int(x, y);
    }

    public Vector3 GetBlockWorldPosition(
        Vector2Int origin,
        Vector2Int size)
    {
        Vector3 bottomLeft = GridToWorld(origin);

        Vector3 offset = new Vector3(
            (size.x - 1) * cellSize / 2f,
            (size.y - 1) * cellSize / 2f,
            0f
        );

        return bottomLeft + offset;
    }

    public bool IsInsideGrid(Vector2Int position)
    {
        return position.x >= 0 &&
               position.x < width &&
               position.y >= 0 &&
               position.y < height;
    }

    public bool IsCellEmpty(Vector2Int position)
    {
        if (grid == null || !IsInsideGrid(position))
            return false;

        return grid[position.x, position.y] == null;
    }

    // Kiểm tra Block tại vị trí mới.
    public bool CanPlaceBlock(
        Block block,
        Vector2Int newOrigin)
    {
        if (block == null)
            return false;

        return CanPlaceBlock(
            newOrigin,
            block.size,
            block
        );
    }

    // Kiểm tra toàn bộ ô mà Block muốn chiếm.
    // ignoreBlock là Block đang được di chuyển.
    public bool CanPlaceBlock(
        Vector2Int origin,
        Vector2Int size,
        Block ignoreBlock = null)
    {
        if (grid == null)
            return false;

        if (size.x <= 0 || size.y <= 0)
            return false;

        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector2Int cell = origin +
                    new Vector2Int(x, y);

                if (!IsInsideGrid(cell))
                    return false;

                Block occupant = grid[cell.x, cell.y];

                if (occupant != null && occupant != ignoreBlock)
                    return false;
            }
        }

        return true;
    }

    public bool RegisterBlock(Block block)
    {
        if (block == null)
            return false;

        if (!CanPlaceBlock(block, block.origin))
        {
            Debug.LogWarning(
                $"Không thể đăng ký Block ID {block.blockId} " +
                $"tại {block.origin}."
            );

            return false;
        }

        SetBlockCells(block, block.origin);

        Debug.Log($"Registered Block ID: {block.blockId}");

        return true;
    }

    public void UnregisterBlock(Block block)
    {
        if (block == null || grid == null)
            return;

        ClearBlockCells(block);
    }

    // Tìm vị trí xa nhất có thể di chuyển mà không xuyên qua Block khác.
    public Vector2Int GetFurthestReachableOrigin(
        Block block,
        Vector2Int targetOrigin)
    {
        if (block == null || grid == null)
            return block != null ? block.origin : Vector2Int.zero;

        Vector2Int delta = targetOrigin - block.origin;

        // Không cho di chuyển chéo.
        if (delta.x != 0 && delta.y != 0)
            return block.origin;

        if (delta == Vector2Int.zero)
            return block.origin;

        Vector2Int direction = new Vector2Int(
            delta.x == 0 ? 0 : (delta.x > 0 ? 1 : -1),
            delta.y == 0 ? 0 : (delta.y > 0 ? 1 : -1)
        );

        int distance = Mathf.Abs(delta.x) + Mathf.Abs(delta.y);

        Vector2Int lastValidOrigin = block.origin;

        for (int step = 1; step <= distance; step++)
        {
            Vector2Int nextOrigin =
                block.origin + direction * step;

            if (!CanPlaceBlock(block, nextOrigin))
                break;

            lastValidOrigin = nextOrigin;
        }

        return lastValidOrigin;
    }

    // Xác nhận và cập nhật vị trí Block.
    public bool TryMoveBlock(
        Block block,
        Vector2Int targetOrigin)
    {
        if (grid == null || block == null || !block.CanMove)
            return false;

        Vector2Int delta = targetOrigin - block.origin;

        if (delta == Vector2Int.zero)
            return true;

        // Chỉ cho di chuyển theo một trục.
        if (delta.x != 0 && delta.y != 0)
            return false;

        Vector2Int direction = new Vector2Int(
            delta.x == 0 ? 0 : (delta.x > 0 ? 1 : -1),
            delta.y == 0 ? 0 : (delta.y > 0 ? 1 : -1)
        );

        int distance = Mathf.Abs(delta.x) + Mathf.Abs(delta.y);

        // Kiểm tra từng ô trung gian.
        for (int step = 1; step <= distance; step++)
        {
            Vector2Int checkOrigin =
                block.origin + direction * step;

            if (!CanPlaceBlock(block, checkOrigin))
                return false;
        }

        // Chỉ cập nhật Grid khi toàn bộ đường đi hợp lệ.
        ClearBlockCells(block);

        block.origin = targetOrigin;

        SetBlockCells(block, block.origin);

        return true;
    }

    private void SetBlockCells(
        Block block,
        Vector2Int origin)
    {
        if (grid == null || block == null)
            return;

        for (int x = 0; x < block.size.x; x++)
        {
            for (int y = 0; y < block.size.y; y++)
            {
                Vector2Int cell = origin +
                    new Vector2Int(x, y);

                if (IsInsideGrid(cell))
                    grid[cell.x, cell.y] = block;
            }
        }
    }

    private void ClearBlockCells(Block block)
    {
        if (grid == null || block == null)
            return;

        for (int x = 0; x < block.size.x; x++)
        {
            for (int y = 0; y < block.size.y; y++)
            {
                Vector2Int cell = block.origin +
                    new Vector2Int(x, y);

                if (IsInsideGrid(cell) &&
                    grid[cell.x, cell.y] == block)
                {
                    grid[cell.x, cell.y] = null;
                }
            }
        }
    }

    private Sprite CreateWhiteSprite()
    {
        Texture2D texture = new Texture2D(
            1, 1, TextureFormat.RGBA32, false
        );

        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f),
            1f
        );
    }

    private void ClearGrid()
    {
        if (boardRoot != null)
        {
            Destroy(boardRoot.gameObject);
            boardRoot = null;
        }

        if (cellSprite != null)
        {
            Texture2D texture = cellSprite.texture;

            Destroy(cellSprite);

            if (texture != null)
                Destroy(texture);

            cellSprite = null;
        }
    }

    private void OnDestroy()
    {
        ClearGrid();
    }
}
