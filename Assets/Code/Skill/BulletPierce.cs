using UnityEngine;

public class BulletPierce : BaseSkill
{
    protected override void OnLevelChanged()
    {
        if (playerStats == null) playerStats = GetComponent<PlayerStats>();
        playerStats.canPierce = true;
    }
}
