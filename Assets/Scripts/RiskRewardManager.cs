using UnityEngine;
public class RiskRewardManager : MonoBehaviour
{
    public float enemyDamageMultiplier = 1f;
    public float dropRateChance = 0.2f;
    private void OnEnable()
    {
        DayNightManager.OnNightStarted += EnableNightMode;
        DayNightManager.OnDayStarted += EnableDayMode;
    }
    private void OnDisable()
    {
        DayNightManager.OnNightStarted -= EnableNightMode;
        DayNightManager.OnDayStarted -= EnableDayMode;
    }
    private void EnableNightMode()
    {
        enemyDamageMultiplier = 1.6f;
        dropRateChance = 0.4f;
        Debug.Log("Night has come");
    }

    private void EnableDayMode()
    {
        enemyDamageMultiplier = 1.0f;
        dropRateChance = 0.2f;
    }
}