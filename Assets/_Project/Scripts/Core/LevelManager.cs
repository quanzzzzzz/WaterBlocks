
using UnityEngine;
using System;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private BlockManager blockManager;
    [SerializeField] private ColorMatchSystem colorMatchSystem;

    [Header("Level Settings")]
    [SerializeField] private float nextLevelDelay = 1f;

    [Serializable]
    public class BlockData
    {
        public BlockColor color;
        public Vector2Int origin;
        public Vector2Int size = Vector2Int.one;
        public MoveAxis axis = MoveAxis.Horizontal;
        public bool frozen;
    }

    private class LevelData
    {
        public string levelName;
        public BlockData[] blocks;
    }

    private LevelData[] levels;
    private int currentLevelIndex = 0;
    private bool isTransitioning = false;

    public int CurrentLevel => currentLevelIndex + 1;

    private void Awake()
    {
        if (colorMatchSystem != null)
        {
            colorMatchSystem.OnLevelCompleted += HandleLevelCompleted;
        }
    }

    private void Start()
    {
        if (gridManager == null ||
            blockManager == null ||
            colorMatchSystem == null)
        {
            Debug.LogError("LevelManager: Missing references!");
            return;
        }

        levels = CreateLevels();

        currentLevelIndex = 0;
        LoadLevel(currentLevelIndex);
    }

    private LevelData[] CreateLevels()
    {
        // =========================
        // LEVEL 1
        // =========================

        LevelData level1 = new LevelData
        {
            levelName = "Level 1",

            blocks = new BlockData[]
            {
                new BlockData
                {
                    color = BlockColor.Red,
                    origin = new Vector2Int(0, 0),
                    size = Vector2Int.one
                },

                new BlockData
                {
                    color = BlockColor.Red,
                    origin = new Vector2Int(5, 5),
                    size = Vector2Int.one
                },

                new BlockData
                {
                    color = BlockColor.Blue,
                    origin = new Vector2Int(0, 5),
                    size = Vector2Int.one
                },

                new BlockData
                {
                    color = BlockColor.Blue,
                    origin = new Vector2Int(5, 0),
                    size = Vector2Int.one
                }
            }
        };

        // =========================
        // LEVEL 2
        // =========================

        LevelData level2 = new LevelData
        {
            levelName = "Level 2",

            blocks = new BlockData[]
            {
                new BlockData
                {
                    color = BlockColor.Red,
                    origin = new Vector2Int(0, 0),
                    size = Vector2Int.one
                },

                new BlockData
                {
                    color = BlockColor.Red,
                    origin = new Vector2Int(3, 2),
                    size = Vector2Int.one
                },

                new BlockData
                {
                    color = BlockColor.Blue,
                    origin = new Vector2Int(5, 5),
                    size = Vector2Int.one
                },

                new BlockData
                {
                    color = BlockColor.Blue,
                    origin = new Vector2Int(2, 3),
                    size = Vector2Int.one
                }
            }
        };

        return new LevelData[]
        {
            level1,
            level2
        };
    }

    private void LoadLevel(int index)
    {
        if (index < 0 || index >= levels.Length)
        {
            Debug.LogError("LevelManager: Invalid level index!");
            return;
        }

        LevelData level = levels[index];

        Debug.Log("Loading " + level.levelName);

        // Xóa Block cũ.
        blockManager.ClearAllBlocks();

        // Tạo Block của Level mới.
        blockManager.SpawnLevel(level.blocks);

        Debug.Log(level.levelName + " loaded successfully!");
    }

    private void HandleLevelCompleted()
    {
        if (isTransitioning)
            return;

        Debug.Log("Level " + CurrentLevel + " completed!");

        StartCoroutine(CompleteLevel());
    }

    private IEnumerator CompleteLevel()
    {
        isTransitioning = true;

        yield return new WaitForSeconds(nextLevelDelay);

        // Còn Level tiếp theo.
        if (currentLevelIndex + 1 < levels.Length)
        {
            currentLevelIndex++;

            Debug.Log("Moving to Level " + CurrentLevel);

            LoadLevel(currentLevelIndex);
        }
        else
        {
            Debug.Log("CONGRATULATIONS! YOU COMPLETED ALL LEVELS!");
        }

        isTransitioning = false;
    }

    private void OnDestroy()
    {
        if (colorMatchSystem != null)
        {
            colorMatchSystem.OnLevelCompleted -= HandleLevelCompleted;
        }
    }
}
