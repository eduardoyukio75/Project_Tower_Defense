using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjecTileDamage : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] float projectile_damage;
    [SerializeField] bool is_Player;

    public float Projectile_damage { get => projectile_damage; set => projectile_damage = value; }

    void Start()
    {
        Destroy(this.gameObject,1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if((collision.gameObject.tag == "Enemy"&&is_Player == false)||collision.gameObject.tag == "Player"&&is_Player == true)
        {
            collision.gameObject.GetComponent<EntityStats>().RemoveHP(projectile_damage);
            Destroy(this.gameObject);
        }
        else if(collision.gameObject.tag == "Wall")
        {
            Destroy(this.gameObject);
        }
    }
}
