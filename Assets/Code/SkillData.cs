using UnityEngine;

public enum SkillID
{
    AutoShoot, // ยิง Enemy ที่ใกล้ที่สุด (Max Lv.3)
    OrbitingBalls,   // สร้างลูกบอลรอบตัว (Max Lv.3)
    SpikedArmor,     // ชนสร้างดาเมจ + ลดดาเมจที่ได้รับ (Max Lv.3)
    BulletPierce,    // [Passive] ลูกกระสุนทะลุ (Max Lv.1)
    BulletBounce,    // [Passive] ลูกกระสุนกระเด้งได้ (Max Lv.1)
    DamageTrail      // สร้างเส้นสร้างดาเมจตามการเคลื่อนที่ (Max Lv.3)
}

[CreateAssetMenu(fileName = "SkillData", menuName = "Scriptable Objects/SkillData")]
public class SkillData : ScriptableObject
{
    public SkillID skillID;
    public string skillName;
    public bool isPassive = false; // ติ๊กถูกสำหรับสกิลที่ไม่สามารถเพิ่ม Level ได้
    [TextArea] public string[] descriptionPerLevel = new string[3];
    public Sprite icon;

    [Header("Level Values (Passive insert only Index 0)")]
    public float[] valuePerLevel = new float[3];
    public int[] countPerLevel = new int[3];
    public GameObject prefab;

    // คืนค่า Max Level อัตโนมัติ (1 ถ้าเป็น Passive ขั้นเดียว, 3 ถ้าเป็นสกิลอัปเกรดได้)
    public int MaxLevel => isPassive ? 1 : 3;
}
