
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorMatchSystem : MonoBehaviour
{
    [Header("Match Settings")]
    [SerializeField] private float matchDelay = 0.1f;

    private readonly Dictionary<string, Coroutine> pendingMatches =
        new Dictionary<string, Coroutine>();

    public event Action OnLevelCompleted;

    // Được gọi sau mỗi lần Block di chuyển thành công.
    public void RefreshMatches()
    {
        Block[] blocks = FindObjectsOfType<Block>();

        HashSet<string> touchingPairs = new HashSet<string>();

        for (int i = 0; i < blocks.Length; i++)
        {
            Block blockA = blocks[i];

            if (blockA == null)
                continue;

            for (int j = i + 1; j < blocks.Length; j++)
            {
                Block blockB = blocks[j];

                if (blockB == null)
                    continue;

                if (blockA.colorType != blockB.colorType)
                    continue;

                if (!AreSideTouching(blockA, blockB))
                    continue;

                string pairKey = GetPairKey(blockA, blockB);

                touchingPairs.Add(pairKey);

                if (!pendingMatches.ContainsKey(pairKey))
                {
                    Coroutine routine = StartCoroutine(
                        MatchAfterDelay(blockA, blockB, pairKey)
                    );

                    pendingMatches.Add(pairKey, routine);
                }
            }
        }

        // Hủy bộ đếm của những cặp đã tách nhau.
        List<string> keysToCancel = new List<string>();

        foreach (var pair in pendingMatches)
        {
            if (!touchingPairs.Contains(pair.Key))
                keysToCancel.Add(pair.Key);
        }

        foreach (string key in keysToCancel)
        {
            StopCoroutine(pendingMatches[key]);
            pendingMatches.Remove(key);
        }
    }

    // Kiểm tra hai hình chữ nhật có cạnh tiếp xúc trực tiếp.
    // Không tính trường hợp chạm góc hoặc chồng lấn.
    private bool AreSideTouching(Block a, Block b)
    {
        int aLeft = a.origin.x;
        int aRight = a.origin.x + a.size.x;

        int aBottom = a.origin.y;
        int aTop = a.origin.y + a.size.y;

        int bLeft = b.origin.x;
        int bRight = b.origin.x + b.size.x;

        int bBottom = b.origin.y;
        int bTop = b.origin.y + b.size.y;

        bool verticalEdgeTouch =
            (aRight == bLeft || bRight == aLeft) &&
            Mathf.Max(aBottom, bBottom) < Mathf.Min(aTop, bTop);

        bool horizontalEdgeTouch =
            (aTop == bBottom || bTop == aBottom) &&
            Mathf.Max(aLeft, bLeft) < Mathf.Min(aRight, bRight);

        return verticalEdgeTouch || horizontalEdgeTouch;
    }

    private IEnumerator MatchAfterDelay(
        Block a,
        Block b,
        string pairKey)
    {
        yield return new WaitForSeconds(matchDelay);

        pendingMatches.Remove(pairKey);

        if (a == null || b == null)
            yield break;

        // Kiểm tra lại trước khi xóa để tránh ghép sai.
        if (a.colorType != b.colorType)
            yield break;

        if (!AreSideTouching(a, b))
            yield break;

        GridManager grid = FindObjectOfType<GridManager>();

        if (grid != null)
        {
            grid.UnregisterBlock(a);
            grid.UnregisterBlock(b);
        }

        Debug.Log(
            $"Matched: {a.colorType} - {b.colorType}"
        );

        Destroy(a.gameObject);
        Destroy(b.gameObject);

        // Chờ Destroy hoàn tất rồi kiểm tra số Block còn lại.
        yield return null;

        Block[] remainingBlocks = FindObjectsOfType<Block>();

        if (remainingBlocks.Length == 0)
        {
            Debug.Log("LEVEL COMPLETED!");

            OnLevelCompleted?.Invoke();
        }
        else
        {
            RefreshMatches();
        }
    }

    private string GetPairKey(Block a, Block b)
    {
        int idA = a.GetInstanceID();
        int idB = b.GetInstanceID();

        if (idA < idB)
            return idA + "_" + idB;

        return idB + "_" + idA;
    }

    private void OnDisable()
    {
        foreach (var pair in pendingMatches)
        {
            if (pair.Value != null)
                StopCoroutine(pair.Value);
        }

        pendingMatches.Clear();
    }
}
