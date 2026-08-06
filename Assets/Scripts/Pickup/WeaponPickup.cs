using UnityEngine;

public class WeaponPickup : Pickup
{
    [SerializeField] WeaponsSO weaponsSO;

    protected override void OnPickup(ActiveWeapon activeWeapon)
    {
        activeWeapon.WeaponPickup(weaponsSO);
    }

}
