
using UnityEngine;

[RequireComponent(typeof(Block))]
[RequireComponent(typeof(BoxCollider2D))]
public class BlockMovement : MonoBehaviour
{
    private GridManager gridManager;
    private Block block;
    private ColorMatchSystem colorMatchSystem;
    private Camera mainCamera;

    private Vector3 pointerStartWorld;
    private Vector2Int previewOrigin;

    private bool isDragging;

    public void Setup(
        GridManager grid,
        Block blockComponent,
        ColorMatchSystem matchSystem)
    {
        gridManager = grid;
        block = blockComponent;
        colorMatchSystem = matchSystem;

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void OnMouseDown()
    {
        if (gridManager == null || block == null ||
            !block.CanMove)
            return;

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        isDragging = true;

        pointerStartWorld = GetPointerWorldPosition();
        previewOrigin = block.origin;
    }

    private void OnMouseDrag()
    {
        if (!isDragging)
            return;

        Vector3 currentPointer = GetPointerWorldPosition();
        Vector3 delta = currentPointer - pointerStartWorld;

        float cellStep = gridManager.CellSize;

        Vector2Int desiredOrigin = block.origin;

        if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y))
        {
            desiredOrigin.x += Mathf.RoundToInt(delta.x / cellStep);
        }
        else
        {
            desiredOrigin.y += Mathf.RoundToInt(delta.y / cellStep);
        }

        // Chặn ngay tại ô cuối cùng hợp lệ.
        previewOrigin = gridManager.GetFurthestReachableOrigin(
            block,
            desiredOrigin
        );

        transform.position = gridManager.GetBlockWorldPosition(
            previewOrigin,
            block.size
        );
    }

    private void OnMouseUp()
    {
        if (!isDragging)
            return;

        isDragging = false;

        if (gridManager == null || block == null)
            return;

        bool moved = gridManager.TryMoveBlock(
            block,
            previewOrigin
        );

        if (!moved)
        {
            transform.position = gridManager.GetBlockWorldPosition(
                block.origin,
                block.size
            );

            return;
        }

        transform.position = gridManager.GetBlockWorldPosition(
            block.origin,
            block.size
        );

        if (colorMatchSystem != null)
            colorMatchSystem.RefreshMatches();
    }

    private Vector3 GetPointerWorldPosition()
    {
        Vector3 mousePosition = Input.mousePosition;

        mousePosition.z = Mathf.Abs(
            mainCamera.transform.position.z
        );

        return mainCamera.ScreenToWorldPoint(mousePosition);
    }
}
