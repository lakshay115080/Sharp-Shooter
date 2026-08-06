using UnityEngine;

[CreateAssetMenu(fileName = "WeaponsSO", menuName = "Scriptable Objects/WeaponsSO")]
public class WeaponsSO : ScriptableObject
{
    public GameObject weaponPrefab;
    public int damage;
    public int magazineSize;
    public float fireRate;
    public bool canZoom;
    public float zoomValue;
    public float zoomSense;
}
