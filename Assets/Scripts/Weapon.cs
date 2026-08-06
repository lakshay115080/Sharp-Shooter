using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] ParticleSystem hitFX;
    [SerializeField] ParticleSystem muzzleFX;
    [SerializeField] LayerMask layerMask;
    RaycastHit hit;
    EnemyHealth em;


    public void Shoot(WeaponsSO weaponsSO)
    {
        muzzleFX.Play();
        if (Physics.Raycast(Camera.main.transform.localPosition, Camera.main.transform.forward, out hit, Mathf.Infinity, layerMask, QueryTriggerInteraction.Ignore))
        {
            Instantiate(hitFX, hit.point, Random.rotation);
            Debug.Log(hit.transform.gameObject.name);

            em = hit.transform.gameObject.GetComponent<EnemyHealth>();
            if (em)
            {
                em.TakeDamage(weaponsSO.damage);
            }
        }
    }
}
