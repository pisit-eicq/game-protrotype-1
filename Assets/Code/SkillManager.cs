using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public List<SkillData> allSkills;
    public const int MAX_EQUIPPED_SKILLS = 3;
    private Dictionary<SkillID, BaseSkill> equippedSkills = new Dictionary<SkillID, BaseSkill>();
    private PlayerStats playerStats;
    
    void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) AddOrUpgradeSkill(allSkills[0]);
        if (Input.GetKeyDown(KeyCode.Alpha2)) AddOrUpgradeSkill(allSkills[1]);
        if (Input.GetKeyDown(KeyCode.Alpha3)) AddOrUpgradeSkill(allSkills[2]);
        if (Input.GetKeyDown(KeyCode.Alpha4)) AddOrUpgradeSkill(allSkills[3]);
        if (Input.GetKeyDown(KeyCode.Alpha5)) AddOrUpgradeSkill(allSkills[4]);
        if (Input.GetKeyDown(KeyCode.Alpha6)) AddOrUpgradeSkill(allSkills[5]);
    }

    public List<SkillData> GetUpgradeOptions(int optionCount = 3)
    {
        List<SkillData> pool;

        if (equippedSkills.Count >= MAX_EQUIPPED_SKILLS)
        {
            // ถ้ามีครบ 3 สกิลแล้ว -> สุ่มได้เฉพาะสกิลที่มีอยู่และยังไม่ถึง Lv.3
            pool = allSkills.Where(s =>
                equippedSkills.ContainsKey(s.skillID) && equippedSkills[s.skillID].CanLevelUp()
            ).ToList();
        }
        else
        {
            // ถ้ายังไม่ครบ 3 สกิล -> สุ่มได้ทั้งสกิลใหม่ และสกิลที่มีอยู่แต่ยังไม่ถึง Lv.3
            pool = allSkills.Where(s =>
                !equippedSkills.ContainsKey(s.skillID) || equippedSkills[s.skillID].CanLevelUp()
            ).ToList();
        }

        // สลับลำดับแบบ Fisher-Yates
        for (int i = 0; i < pool.Count; i++)
        {
            int rand = Random.Range(i, pool.Count);
            (pool[i], pool[rand]) = (pool[rand], pool[i]);
        }

        return pool.Take(optionCount).ToList();
    }

    // เรียกเมื่อรับสกิลใหม่ หรือรับสกิลเดิมเพื่ออัปเลเวล
    public void AddOrUpgradeSkill(SkillData chosenData)
    {
        if (equippedSkills.TryGetValue(chosenData.skillID, out BaseSkill existing))
        {
            existing.LevelUp();
            return;
        }

        if (equippedSkills.Count >= MAX_EQUIPPED_SKILLS)
        {
            Debug.LogWarning("Already get max skills.");
            return;
        }

        BaseSkill newSkill = CreateSkillComponent(chosenData.skillID);
        if (newSkill != null)
        {
            newSkill.Initialize(chosenData, playerStats);
            equippedSkills.Add(chosenData.skillID, newSkill);
        }
    }

    private BaseSkill CreateSkillComponent(SkillID id)
    {
        return id switch
        {
            SkillID.AutoShoot => gameObject.AddComponent<AutoShoot>(),
            SkillID.OrbitingBalls   => gameObject.AddComponent<OrbitingBalls>(),
            SkillID.SpikedArmor     => gameObject.AddComponent<SpikedArmor>(),
            SkillID.BulletPierce    => gameObject.AddComponent<BulletPierce>(),
            SkillID.BulletBounce    => gameObject.AddComponent<BulletBounce>(),
            SkillID.DamageTrail     => gameObject.AddComponent<DamageTrail>(),
            _ => null
        };
    }
}
