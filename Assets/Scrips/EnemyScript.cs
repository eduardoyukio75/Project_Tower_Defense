using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    private EntityStats entityStats;
    [SerializeField] private float move_Speed = 1f;
    private GameObject playerObject;

    void Start()
    {
        playerObject = GameObject.FindGameObjectWithTag("Player");
        entityStats = GetComponent<EntityStats>(); // se o script EntityStats está no mesmo objeto
        // Se o EntityStats é do Player:
        // entityStats = playerObject.GetComponent<EntityStats>();
    }

    void FixedUpdate()
    {
        FollowPlayer();
    }

    void FollowPlayer()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            playerObject.transform.position,
            move_Speed * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            var playerStats = collision.gameObject.GetComponent<EntityStats>();
            if (playerStats != null)
            {
                playerStats.RemoveHP(entityStats.Attack_damage);
            }

            Destroy(gameObject); // inimigo se destrói ao tocar o player
        }
    }

}
