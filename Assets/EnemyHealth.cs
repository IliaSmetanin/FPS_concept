using UnityEngine;
using cowsins;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    public float maxHealth = 50f;
    private float currentHealth;
    private bool isDead = false;

    // Свойства для интерфейса IDamageable
    public float Health => currentHealth;
    public float Shield => 0f;
    public bool IsDead => isDead; // Теперь движок знает, мертв ли враг

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void Damage(float damageAmount, bool isHeadshot)
    {
        if (isDead) return; // Если уже мертв, не получаем урон

        currentHealth -= damageAmount;
        Debug.Log("Враг получил урон! Осталось ХП: " + currentHealth);

        GetComponent<Renderer>().material.color = Color.yellow;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Враг убит!");
        Destroy(gameObject);
    }
}