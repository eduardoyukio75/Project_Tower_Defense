using System.Collections.Generic;
using UnityEngine;

public class SpawManeger : MonoBehaviour
{
    [SerializeField] List<GameObject> spawn_point;
    [SerializeField] List<GameObject> enemies;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawEnemies();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawEnemies()
    {
        foreach (GameObject sp in spawn_point)
        {
            int random_enemy = Random.Range(0, 2);
            Instantiate(enemies[random_enemy], sp.transform.position, Quaternion.identity);
        }
    }
}
