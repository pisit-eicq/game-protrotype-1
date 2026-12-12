using UnityEngine;

public abstract class BaseSkill : MonoBehaviour
{

    public SkillData data;
    public int currentLevel { get; private set; } = 1;

    public virtual void Initialize(SkillData skillData, PlayerStats stats)
    {
        data = skillData;
        playerStats = stats;
        currentLevel = 1;
        OnLevelChanged();
    }

    protected PlayerStats playerStats;

    // เช็คกับ MaxLevel ของสกิลนั้นๆ (ถ้า isPassiveOneTime = true จะคืนค่า false ทันทีที่รับมา)
    public bool CanLevelUp() => currentLevel < data.MaxLevel;

    public void LevelUp()
    {
        if (!CanLevelUp()) return;
        currentLevel++;
        OnLevelChanged();
    }

    protected int LevelIndex => Mathf.Clamp(currentLevel - 1, 0, data.MaxLevel - 1);
    protected abstract void OnLevelChanged();
}
