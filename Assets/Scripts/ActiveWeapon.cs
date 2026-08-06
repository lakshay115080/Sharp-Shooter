using StarterAssets;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
#pragma warning disable CS0618 // Type or member is obsolete
    CinemachineVirtualCamera virtualCamera;
    Weapon weapon;
    [SerializeField] WeaponsSO weaponsSO;
    [SerializeField] WeaponsSO startingWeapon;
    FirstPersonController fpc;
    [SerializeField] GameObject zoomVignette;
    [SerializeField] TMP_Text currentAmmoUI;
    [SerializeField] TMP_Text TotalAmmoUI;
    int currentAmmo;

    float defaultFOV;
    float defaultSense;

    float initTime;

    void Start()
    {
        weapon = FindFirstObjectByType<Weapon>();
        WeaponPickup(startingWeapon);
#pragma warning disable CS0618 // Type or member is obsolete
        virtualCamera = FindFirstObjectByType<CinemachineVirtualCamera>();
        fpc = FindFirstObjectByType<FirstPersonController>();
        initTime = weaponsSO.fireRate;
        defaultFOV = virtualCamera.m_Lens.FieldOfView;
        defaultSense = 1;
    }
    void Update()
    {
        initTime += Time.deltaTime;
        HandleShoot();
        HandleZoom();
    }

    private void HandleShoot()
    {
        if (Input.GetKey(KeyCode.Mouse0) && currentAmmo > 0)
        {
            if (initTime >= weaponsSO.fireRate)
            {
                weapon.Shoot(weaponsSO);
                ChangeAmmo(-1);

                initTime = 0;
            }
        }
    }

    private void HandleZoom()
    {
        if (Input.GetKey(KeyCode.Mouse1))
        {
            if (!weaponsSO.canZoom) return;
            virtualCamera.m_Lens.FieldOfView = weaponsSO.zoomValue;
            zoomVignette.SetActive(true);
            fpc.ChangeSense(weaponsSO.zoomSense);
        }
        else
        {
            virtualCamera.m_Lens.FieldOfView = defaultFOV;
            zoomVignette.SetActive(false);
            fpc.ChangeSense(defaultSense);
        }
    }

    public void WeaponPickup(WeaponsSO weaponsSO)
    {
        Debug.Log($"Active Weapon is : {weaponsSO.name}");
        if (weapon)
        {
            Destroy(weapon.gameObject);
        }
        Weapon newWeapon = Instantiate(weaponsSO.weaponPrefab, transform).GetComponent<Weapon>();
        weapon = newWeapon;
        TotalAmmoUI.text = weaponsSO.magazineSize.ToString("D2");
        currentAmmo = weaponsSO.magazineSize;
        currentAmmoUI.text = currentAmmo.ToString("D2");
        this.weaponsSO = weaponsSO;
    }

    public void ChangeAmmo(int amount)
    {
        currentAmmo += amount;
        currentAmmoUI.text = currentAmmo.ToString("D2");

    }
}
