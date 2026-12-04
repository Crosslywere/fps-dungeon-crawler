using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Generator : MonoBehaviour
{
    public int Seed = 0;

    [Header("Room Types")]
    public Room IRoom;

    public Room LRoom;

    public Room TRoom;

    public Room XRoom;

    public Room EmptyRoom;

    [Header("Grid Size")]
    public uint Length = 5;

    public uint Width = 5;

    void Awake()
    {
        Random.InitState(Seed);
    }

    // Wave collapse funtion goes here
    void Start()
    {
        StartCoroutine(WaveCollapse());
    }

    IEnumerator WaveCollapse()
    {
        (char, int)[,] grid = new (char, int)[Length, Width];
        while (LowestEntropySelector(out var index, out var options, grid))
        {
            grid[index.x, index.y] = options[Random.Range(0, options.Count)];
            yield return null;
        }
        SpawnGrid(grid);
    }

    void SpawnGrid((char, int)[,] grid)
    {
        for (int x = 0; x < grid.GetLength(0); x++)
        {
            for (int y = 0; y < grid.GetLength(1); y++)
            {
                switch(grid[x, y].Item1)
                {
                    case 'L':
                        Instantiate(LRoom,
                                transform.position +
                                (x + 0.5f - Length / 2f) * 3 * Vector3.right + 
                                (y + 0.5f - Width / 2f) * 3 * Vector3.forward,
                                Quaternion.Euler(90 * grid[x, y].Item2 * Vector3.up),
                                transform);
                        break;
                    case 'I':
                    case 'T':
                    case 'X':
                    default:
                        Instantiate(EmptyRoom,
                                transform.position + 
                                (x + 0.5f - Length / 2f) * 3 * Vector3.right + 
                                (y + 0.5f - Width / 2f) * 3 * Vector3.forward,
                                Quaternion.Euler(90 * grid[x, y].Item2 * Vector3.up),
                                transform);
                        break;
                }
            }
        }
    }

    bool LowestEntropySelector(out Vector2Int index, out List<(char, int)> options, (char, int)[,] grid)
    {
        bool available = false;
        index = new();
        options = new();
        int entropy = int.MaxValue;
        for (int x = 0; x < grid.GetLength(0); x++)
        {
            for (int y = 0; y < grid.GetLength(1); y++)
            {
                int score = entropy;
                if (grid[x, y].Item1 == 0)
                {
                    available = true;
                    if (IsEdgeX(x) && IsEdgeY(y))
                    {
                        // Corner detected (at start has the lowest entropy)
                        score = 2; // 2 Types with 1 rotation each
                        char[] types = { ' ', 'L' };
                        options.Add((' ', 0));
                        options.Add(('L', 0));
                    }
                    else if (IsEdgeX(x))
                    {
                        // On edge
                        // if (type == ' ')
                        options.Add((' ', 0));
                        score = 1;
                    }
                    else if (IsEdgeY(y))
                    {
                        // On edge
                        options.Add((' ', 0));
                        score = 1;
                    }
                    else
                    {
                        // Inside the grid
                        options.Add((' ', 0));
                        score = 1;
                    }
                }
                else
                {
                    continue;
                }
                if (score < entropy)
                {
                    entropy = score;
                    index = new(x, y);

                }
            }
        }
        return available;
    }

    bool IsEdgeX(int x)
    {
        return x == 0 || x == Length - 1;
    }

    bool IsEdgeY(int y)
    {
        return y == 0 || y == Width - 1;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        for (int i = 0; i < Length; i++)
        {
            for (int j = 0; j < Width; j++)
            {
                Gizmos.DrawWireCube(transform.position + Vector3.up + 
                    Vector3.right * (i + .5f - Length / 2f) * 3 + 
                    Vector3.forward * (j + .5f - Width / 2f) * 3,
                    new(3, 2, 3));
            }
        }
    }
}
