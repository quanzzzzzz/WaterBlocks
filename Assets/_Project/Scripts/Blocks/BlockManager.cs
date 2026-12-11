
using UnityEngine;

public class BlockManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private ColorMatchSystem colorMatchSystem;

    [Header("Block Settings")]
    [SerializeField] private int nextBlockId = 1;

    // Tạo tất cả Block của một Level.
    public void SpawnLevel(LevelManager.BlockData[] levelBlocks)
    {
        if (gridManager == null || blockPrefab == null)
        {
            Debug.LogError(
                "BlockManager: Missing references!"
            );
            return;
        }

        if (levelBlocks == null)
        {
            Debug.LogError("Level không có dữ liệu Block!");
            return;
        }

        nextBlockId = 1;

        for (int i = 0; i < levelBlocks.Length; i++)
        {
            LevelManager.BlockData data = levelBlocks[i];

            SpawnBlock(
                data.color,
                data.origin,
                data.size,
                data.axis,
                data.frozen
            );
        }

        Debug.Log(
            $"Spawned {levelBlocks.Length} blocks."
        );
    }

    // Tạo một Block.
    public Block SpawnBlock(
        BlockColor color,
        Vector2Int origin,
        Vector2Int size,
        MoveAxis axis,
        bool frozen = false)
    {
        if (gridManager == null || blockPrefab == null)
            return null;

        if (size.x <= 0 || size.y <= 0)
        {
            Debug.LogError("Kích thước Block không hợp lệ!");
            return null;
        }

        Vector3 worldPosition =
            gridManager.GetBlockWorldPosition(origin, size);

        GameObject blockObject = Instantiate(
            blockPrefab,
            worldPosition,
            Quaternion.identity,
            transform
        );

        Block block = blockObject.GetComponent<Block>();

        SpriteRenderer sr =
            blockObject.GetComponent<SpriteRenderer>();

        BlockMovement movement =
            blockObject.GetComponent<BlockMovement>();

        if (block == null || sr == null || movement == null)
        {
            Debug.LogError(
                "Block Prefab phải có Block, SpriteRenderer " +
                "và BlockMovement!"
            );

            Destroy(blockObject);
            return null;
        }

        block.Initialize(
            nextBlockId++,
            color,
            origin,
            size,
            axis,
            frozen
        );

        // Đồng bộ kích thước Block với Grid.
        float visualWidth =
            size.x * gridManager.CellSize - gridManager.CellGap;

        float visualHeight =
            size.y * gridManager.CellSize - gridManager.CellGap;

        blockObject.transform.localScale = new Vector3(
            visualWidth,
            visualHeight,
            1f
        );

        sr.sortingOrder = 2;

        // Kết nối hệ thống kéo thả và ghép màu.
        movement.Setup(
            gridManager,
            block,
            colorMatchSystem
        );

        // Đăng ký Block vào Grid.
        if (!gridManager.RegisterBlock(block))
        {
            Debug.LogError(
                $"Không thể đăng ký Block ID {block.blockId}"
            );

            Destroy(blockObject);
            return null;
        }

        Debug.Log(
            $"Spawned Block {block.blockId}: {color}"
        );

        return block;
    }

    // Xóa tất cả Block của Level hiện tại.
    public void ClearAllBlocks()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);

            Block block = child.GetComponent<Block>();

            if (block != null)
            {
                gridManager.UnregisterBlock(block);
            }

            Destroy(child.gameObject);
        }

        Debug.Log("All old blocks cleared.");
    }

    // Xóa một Block cụ thể.
    public void RemoveBlock(Block block)
    {
        if (block == null)
            return;

        gridManager.UnregisterBlock(block);

        Destroy(block.gameObject);
    }
}
