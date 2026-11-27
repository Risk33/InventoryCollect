using System.ComponentModel;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnerItem : MonoBehaviour
{
    [SerializeField] float spawnInterval = 1f;
    [SerializeField] int spawnCount = 1;

    [SerializeField] Transform playerTr;
    [SerializeField, Description("Spawn in X by player.y by X area")] float range;

    [SerializeField] public bool canSpawn;


    [SerializeField] GameObject[] spawnPrefebs;

    float timer = 0f;
    void Update()
    {
        if (!canSpawn) return;
        

        if(timer <= 0f)
        {
            for (int i = 0; i < spawnCount; ++i)
            {
                Instantiate(spawnPrefebs[Random.Range(0, spawnPrefebs.Length)], new Vector3(playerTr.position.x + Random.Range(-range, range), playerTr.position.y, playerTr.position.z + Random.Range(-range, range)), Quaternion.identity);
            }
            timer = spawnInterval;
        }
        
        timer -= Time.deltaTime;
    }
}
