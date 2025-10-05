using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityStats : MonoBehaviour
{
    [SerializeField] private float max_hp;
    [SerializeField] private float hp;
    [SerializeField] private float base_speed;
    [SerializeField] private float attack_damage;
    [SerializeField] private float attack_speed;
    [SerializeField] private float time_to_coolDown;

    public float Max_hp { get => max_hp; set => max_hp = value; }
    public float Hp { get => hp; set => hp = value; }
    public float Attack_damage { get => attack_damage; set => attack_damage = value; }
    public float Attack_speed { get => attack_speed; set => attack_speed = value; }
    public float Base_speed { get => base_speed; set => base_speed = value; }
    public float Time_to_coolDown { get => time_to_coolDown; set => time_to_coolDown = value; }

    private void Start()
    {
        hp = max_hp;
    }
    private void Update()
    {
    }
    void Death()
    {
        if(hp <= 0)
        {
            Destroy(this.gameObject);
        }
    }
    public void RemoveHP(float hp_to_remove)
    {
        hp -= hp_to_remove;
        Death();
    }
}
