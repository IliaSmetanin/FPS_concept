using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null || agent == null) return;

        // Главная проверка: если агент не на NavMesh, пробуем его туда поставить
        if (!agent.isOnNavMesh)
        {
            // Ищем ближайшую точку на NavMesh в радиусе 5 метров
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                agent.Warp(hit.position); // Принудительно перемещаем агента на NavMesh
            }
            else
            {
                return; // Если NavMesh рядом нет, пропускаем кадр, чтобы не было ошибки
            }
        }

        // Теперь, когда агент точно на NavMesh, можно безопасно задать цель
        agent.SetDestination(player.position);
    }
}