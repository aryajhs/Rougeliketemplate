using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PowerUpButton : MonoBehaviour
{
    public TMP_Text label;
    private System.Action applyAction;

    public enum PowerUpType { MaxHealth, Heal, FireRate, Damage, MoveSpeed, MultiShot }

    public void SetPowerUp(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.MaxHealth:
                label.text = "+5% Max Health";
                applyAction = () => FindFirstObjectByType<PlayerHealth>().IncreaseMaxHealth(0.05f);
                break;
            case PowerUpType.Heal:
                label.text = "Heal +20";
                applyAction = () => FindFirstObjectByType<PlayerHealth>().Heal(20);
                break;
            case PowerUpType.FireRate:
                label.text = "Fire Rate Up";
                applyAction = () => {
                    var shoot = FindFirstObjectByType<Shooting>();
                    if (shoot != null) shoot.fireRate *= 0.8f;
                };
                break;
            case PowerUpType.Damage:
                label.text = "Damage Up";
                applyAction = () => {
                    var shoot = FindFirstObjectByType<Shooting>();
                    if (shoot != null) shoot.damage += 1;
                };
                break;
            case PowerUpType.MoveSpeed:
                label.text = "Move Speed Up";
                applyAction = () => FindFirstObjectByType<PlayerMovement>().moveSpeed += 1f;
                break;
            case PowerUpType.MultiShot:
                label.text = "Multi-Shot";
                applyAction = () => {
                    var shoot = FindFirstObjectByType<Shooting>();
                    if (shoot != null) shoot.multiShotCount++;
                };
                break;
        }
    }

    public void ApplyPowerUp()
    {
        applyAction?.Invoke();
    }
}
