using UnityEngine;
[CreateAssetMenu(fileName = "NewEnemyStats", menuName = "Game/Enemy Stats")]
public class EnemyStats : ScriptableObject
{
    [Header("Base Stats")]
    public float maxHealth, moveSpeed, stunResistance;
    [Header("Fighting Stats")]
    public float damage, attackRange;
}