using UnityEngine;

public class SpikedArmor : BaseSkill
{
    protected override void OnLevelChanged()
    {
        // Damage reduction
        playerStats.damageReduction = data.valuePerLevel[LevelIndex];
        // Contact damage
        //playerStats.contactDamage = data.countPerLevel[LevelIndex];
        // Kill on contact
        playerStats.canKillOnContact = true;
    }
}
