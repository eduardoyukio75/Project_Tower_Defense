using Unity.VisualScripting;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] GameObject projectile_;
    EntityStats entity_stats;
    float cooldown_;
    bool can_attack = true;
    GameObject player_obj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        entity_stats = gameObject.GetComponent<EntityStats>();
        player_obj = GameObject.FindGameObjectWithTag("Player");
    }
    // Update is called once per frame
    void Update()
    {
        if (can_attack == true)
        {
            GameObject projectile_instance = Instantiate(projectile_, transform.position, Quaternion.identity);
            projectile_instance.GetComponent<ProjecTileDamage>().Projectile_damage = entity_stats.Attack_damage;
            Vector2 projectile_direction = player_obj.transform.position - transform.position;
            projectile_direction.Normalize();

            projectile_instance.GetComponent<Rigidbody2D>().AddForce(projectile_direction * 10, ForceMode2D.Impulse);

            can_attack = false;
            cooldown_ = 0;

        }
        CoolDown();
    }
    void CoolDown()
    {
        if (cooldown_ > entity_stats.Attack_speed && can_attack == false)
        {
            can_attack = true;
        }
        else
        {
            cooldown_ += Time.deltaTime;
        }
    }
}
