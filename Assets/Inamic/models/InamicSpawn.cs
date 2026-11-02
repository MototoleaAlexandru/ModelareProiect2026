using System.Collections.Generic;
using UnityEngine;

public class InamicSpawn : MonoBehaviour
{
    [Header("Referinte")]
    public GameObject enemyPrefab;   
    public Transform player;      

    [Header("Spawn")]
    public float spawnInterval = 5f; 
    public int maxEnemies = 10;     
    public float minSpawnDistance = 8f;
    public float maxSpawnDistance = 15f; 

    [Header("Teren")]
    public LayerMask groundMask;   
    public float rayHeight = 20f;    

    private readonly List<GameObject> enemies = new List<GameObject>();
    private float timer;

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (player == null || enemyPrefab == null) return;

        
        enemies.RemoveAll(e => e == null);

        
        if (enemies.Count == 0)
        {
            SpawnEnemy();
            timer = 0f;
            return;
        }

        
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            if (enemies.Count < maxEnemies)
                SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        Vector3 pos = GetSpawnPosition();
        GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
        enemies.Add(enemy);

        LogicaInamic ai = enemy.GetComponent<LogicaInamic>();
        if (ai != null) ai.player = player;
    }

    Vector3 GetSpawnPosition()
    {
        Vector2 dir = Random.insideUnitCircle.normalized;
        float dist = Random.Range(minSpawnDistance, maxSpawnDistance);
        Vector3 pos = player.position + new Vector3(dir.x, 0f, dir.y) * dist;

        Vector3 rayStart = pos + Vector3.up * rayHeight;
        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, rayHeight * 2f, groundMask))
            pos.y = hit.point.y;
        else
            pos.y = player.position.y;

        return pos;
    }

    void OnDrawGizmosSelected()
    {
        if (player == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(player.position, minSpawnDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(player.position, maxSpawnDistance);
    }
}