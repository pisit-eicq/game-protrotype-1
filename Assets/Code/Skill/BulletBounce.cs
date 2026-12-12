using UnityEngine;

public class BulletBounce : BaseSkill
{
    protected override void OnLevelChanged()
    {
        if (playerStats == null) playerStats = GetComponent<PlayerStats>();
        playerStats.canBounce = true;
    }
}
