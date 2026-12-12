using System.Collections.Generic;
using UnityEngine;

public class DamageTrail : BaseSkill
{
    public float spawnDistance = 0.4f;
    private Vector2 lastSpawnPos;
    private LineRenderer lineRenderer;
    private List<GameObject> trailNodes = new List<GameObject>();

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = 0.25f;
        lineRenderer.endWidth = 1f;
    }

    protected override void OnLevelChanged()
    {
        lastSpawnPos = transform.position;
    }

    void Update()
    {
        // 1. วางจุดดาเมจเมื่อ Player เคลื่อนที่เกินระยะที่กำหนด
        if (Vector2.Distance(transform.position, lastSpawnPos) >= spawnDistance)
        {
            SpawnTrailNode();
            lastSpawnPos = transform.position;
        }

        // 2. ล้างจุดที่หมดอายุแล้วอัปเดตเส้น LineRenderer
        trailNodes.RemoveAll(node => node == null);
        lineRenderer.positionCount = trailNodes.Count;
        for (int i = 0; i < trailNodes.Count; i++)
        {
            lineRenderer.SetPosition(i, trailNodes[i].transform.position);
        }
    }

    private void SpawnTrailNode()
    {
        GameObject node = Instantiate(data.prefab, transform.position, Quaternion.identity);
        float duration = data.countPerLevel[LevelIndex];
        int damage = Mathf.RoundToInt(data.valuePerLevel[LevelIndex]);

        // ตั้งค่าให้จุดทำดาเมจนี้หายไปเองเมื่อครบเวลา
        TrailHazard hazard = node.GetComponent<TrailHazard>();
        if (hazard != null)
        {
            // hazard.Setup(damage, duration);
            hazard.Setup(duration);
        }
        else
        {
            Destroy(node, duration);
        }

        trailNodes.Add(node);
    }
}
