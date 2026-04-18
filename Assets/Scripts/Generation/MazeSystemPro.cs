using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using Labirint.Player;

public class MazeSystemPro : MonoBehaviour
{
    [Header("Maze Settings")]
    [SerializeField] private int width = 15;
    [SerializeField] private int length = 15;
    [SerializeField] private float cellSize = 2f;
    [SerializeField] [Range(0, 100)] private int wallRemovalChance = 25; 

    [Header("Prefabs")]
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject safeZonePrefab;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject[] playerPrefabs;

    [Header("References")]
    [SerializeField] private Transform floor;

    private int[,] maze;
    private int exitX, exitY;

    private void Start()
    {
        if (Labirint.Core.GameManager.Instance != null && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "GameScene")
        {
            var gm = Labirint.Core.GameManager.Instance;
            if (GameObject.Find("MenuManager") == null)
            {
                 width = gm.mazeWidth;
                 length = gm.mazeLength;
            }
        }

        // КРИТИЧЕСКОЕ ИСПРАВЛЕНИЕ: Лабиринт работает правильно только с нечетными числами.
        // Если пришло четное (например, 20), мы делаем его 21. Это убирает эффект "толстых стен".
        if (width % 2 == 0) width++;
        if (length % 2 == 0) length++;

        Debug.Log("<color=magenta>[MAZE] Итоговый размер лабиринта: " + width + "x" + length + "</color>");

        GenerateAdvanced();
        DrawMaze();
    }

    private void GenerateAdvanced()
    {
        maze = new int[width, length];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < length; y++)
                maze[x, y] = 1;

        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        Vector2Int start = new Vector2Int(1, 1);
        maze[start.x, start.y] = 0;
        stack.Push(start);

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek();
            List<Vector2Int> neighbors = GetUnvisitedNeighbors(current);

            if (neighbors.Count > 0)
            {
                Vector2Int next = neighbors[Random.Range(0, neighbors.Count)];
                maze[(current.x + next.x) / 2, (current.y + next.y) / 2] = 0;
                maze[next.x, next.y] = 0;
                stack.Push(next);
            }
            else
            {
                stack.Pop();
            }
        }

        for (int x = 2; x < width - 2; x++)
            for (int y = 2; y < length - 2; y++)
                if (maze[x, y] == 1 && Random.Range(0, 100) < wallRemovalChance)
                    maze[x, y] = 0;

        exitX = (width % 2 == 0) ? width - 3 : width - 2;
        exitY = (length % 2 == 0) ? length - 3 : length - 2;
        
        maze[exitX, exitY] = 0;
        maze[exitX - 1, exitY] = 0; 
        maze[exitX, exitY - 1] = 0; 
    }

    private List<Vector2Int> GetUnvisitedNeighbors(Vector2Int p)
    {
        List<Vector2Int> n = new List<Vector2Int>();
        if (p.x > 2 && maze[p.x - 2, p.y] == 1) n.Add(new Vector2Int(p.x - 2, p.y));
        if (p.x < width - 3 && maze[p.x + 2, p.y] == 1) n.Add(new Vector2Int(p.x + 2, p.y));
        if (p.y > 2 && maze[p.x, p.y - 2] == 1) n.Add(new Vector2Int(p.x, p.y - 2));
        if (p.y < length - 3 && maze[p.x, p.y + 2] == 1) n.Add(new Vector2Int(p.x, p.y + 2));
        return n;
    }

    private void DrawMaze()
    {
        GameObject container = new GameObject("MazeContainer");

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < length; y++)
            {
                if (maze[x, y] == 1 && wallPrefab != null)
                {
                    // Опускаем стены на уровень пола (1.0f - это стандарт для куба высотой 2м)
                    Instantiate(wallPrefab, new Vector3(x * cellSize, 1f, y * cellSize), Quaternion.identity, container.transform);
                }
            }
        }

        if (floor != null)
        {
            floor.position = new Vector3((width * cellSize) / 2f - (cellSize / 2f), 0, (length * cellSize) / 2f - (cellSize / 2f));
            floor.localScale = new Vector3(width * cellSize / 10f, 1, length * cellSize / 10f);
            
            Physics.SyncTransforms();
            var surface = floor.GetComponent<NavMeshSurface>();
            if (surface == null) surface = floor.gameObject.AddComponent<NavMeshSurface>();
            if (surface != null) surface.BuildNavMesh();
        }

        if (safeZonePrefab != null)
        {
            GameObject sz = Instantiate(safeZonePrefab, new Vector3(exitX * cellSize, 0.02f, exitY * cellSize), Quaternion.identity);
            
            // ГАРАНТИЯ №1: Принудительный огромный триггер
            BoxCollider bc = sz.GetComponent<BoxCollider>();
            if (bc == null) bc = sz.AddComponent<BoxCollider>();
            bc.isTrigger = true;
            bc.size = new Vector3(3f, 10f, 3f); // Размер почти на всю клетку и 10 метров в высоту
            bc.center = new Vector3(0, 5f, 0);

            // ГАРАНТИЯ №2: Убеждаемся, что на финише ЕСТЬ скрипт логики
            if (sz.GetComponent<Labirint.Generation.SafeZone>() == null)
                sz.AddComponent<Labirint.Generation.SafeZone>();
        }

        SpawnPlayer();
        StartCoroutine(SpawnEnemyDelayed());
    }

    private void SpawnPlayer()
    {
        int pIndex = 0;
        if (Labirint.Core.GameManager.Instance != null)
            pIndex = Labirint.Core.GameManager.Instance.selectedCharacterIndex;

        if (playerPrefabs != null && pIndex < playerPrefabs.Length && playerPrefabs[pIndex] != null)
        {
            GameObject player = Instantiate(playerPrefabs[pIndex], new Vector3(cellSize, 1f, cellSize), Quaternion.identity);
            player.tag = "Player"; // Это критически важно для SafeZone!

            // Если вдруг на префабе нет коллайдера
            if (player.GetComponent<Collider>() == null)
            {
                var cap = player.AddComponent<CapsuleCollider>();
                cap.height = 2f;
                cap.radius = 0.5f;
            }

            if (player.GetComponent<PlayerController>() == null)
            {
                if (pIndex == 1) player.AddComponent<ScoutController>();
                else player.AddComponent<StandardController>();
            }
        }
    }

    private IEnumerator SpawnEnemyDelayed()
    {
        yield return new WaitForSeconds(3f);
        if (enemyPrefab != null)
        {
            Vector3 spawnPos = new Vector3(cellSize, 1f, cellSize);
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
    }
}
