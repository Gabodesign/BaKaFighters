using UnityEngine;
[RequireComponent(typeof(CircleCollider2D))]
public class WeaponPickups : MonoBehaviour
{
    [SerializeField] private WeaponUI weaponUI;  

    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            WeaponController weaponController = other.GetComponent<WeaponController>();
            if (weaponController != null)
            {
                weaponController.UpgradeWeapon();
                weaponUI.UpdateWeaponUI(weaponController.WeaponEquip, weaponController.currentWeaponLevel, weaponController.weaponsData);
                if(TryGetComponent(out SaveableObject saveable)) saveable.MarkDestroyed();
                AudioManager.instance.PlaySFX(AudioManager.instance.powerupWeapon);
                Destroy(gameObject);
            }
        }
    }

}
