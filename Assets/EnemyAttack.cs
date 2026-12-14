using UnityEngine;
using cowsins; // Обязательно подключаем пространство имен FPS Engine

public class EnemyAttack : MonoBehaviour
{
    public float attackRange = 2.0f;
    public float damage = 10f;
    public float attackCooldown = 1.5f;

    private Transform player;
    private PlayerStats playerStats; // Ссылка на здоровье игрока
    private float nextAttackTime = 0f;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            // Находим компонент здоровья игрока
            playerStats = player.GetComponent<PlayerStats>();
        }
    }

    void Update()
    {
        if (player == null || playerStats == null) return;

        // Если игрок близко и время перезарядки прошло
        if (Vector3.Distance(transform.position, player.position) <= attackRange)
        {
            if (Time.time >= nextAttackTime)
            {
                // Наносим урон напрямую через метод Damage из FPS Engine
                playerStats.Damage(damage, false);

                nextAttackTime = Time.time + attackCooldown;
                Debug.Log("Враг нанес удар! Урон: " + damage);
            }
        }
    }
}