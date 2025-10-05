using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovememnt : MonoBehaviour
{
    // Start is called before the first frame update
    /*[SerializeField] private float base_speed;
    [SerializeField] private float move_speed;
    //Stats
    [SerializeField] private int max_Hp;
    [SerializeField] private int hp;*/
    EntityStats entityStats;
    private float move_speed;

    void Start()
    {
        entityStats = GetComponent<EntityStats>();
        entityStats.Base_speed = 1200;
        entityStats.Max_hp = 100;
        entityStats.Hp = entityStats.Max_hp;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        WASDMove();
    }

    void WASDMove()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(horizontal*move_speed* Time.deltaTime, vertical*move_speed*Time.deltaTime));

        if((horizontal>0 || horizontal<0)&&(vertical>0|| vertical < 0))
        {
            move_speed = entityStats.Base_speed * 0.66f;
        }
        else
        {
            move_speed = entityStats.Base_speed;
        }
    }


}
