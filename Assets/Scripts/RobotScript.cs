using UnityEngine;
using UnityEngine.AI;

public class RobotScript : MonoBehaviour
{
    [SerializeField] GameObject target;
    EnemyHealth em;
    NavMeshAgent agent;
    const string PLAYER_TAG = "Player";

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        em = GetComponent<EnemyHealth>();
    }

    void Update()
    {
        agent.SetDestination(target.transform.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(PLAYER_TAG))
        {
            em.SelfDestruct();
        }
    }
}
