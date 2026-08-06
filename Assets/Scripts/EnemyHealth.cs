using Unity.Mathematics;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int health = 3;
    [SerializeField] GameObject explosionFX;
    PlayerHealth ph;
    const string PLAYER_TAG = "Player";

    void Start()
    {
        ph = FindFirstObjectByType<PlayerHealth>();
    }

    void Update()
    {
        if (health <= 0)
        {
            SelfDestruct();
        }
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log(health);
    }

    public void SelfDestruct()
    {
        Collider[] collisions = Physics.OverlapSphere(transform.position, 2f);

        foreach (Collider collision in collisions)
        {
            if (collision.gameObject.CompareTag(PLAYER_TAG))
            {
                ph.TakeDamage(4);
            }
        }


        Vector3 explosionPos = new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z);
        Instantiate(explosionFX, explosionPos, quaternion.identity);
        Destroy(gameObject);
    }
}
