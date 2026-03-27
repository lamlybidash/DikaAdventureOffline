using UnityEngine;

public class Guide : MonoBehaviour
{
    public Transform player;

    [Header("Distance Settings")]
    public float maxDistance = 5f;   // xa nhất → invisible
    public float minDistance = 1f;   // gần nhất → fully visible

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (player == null) return;

        float distance = Mathf.Abs(transform.position.x - player.position.x);

        // Nội suy alpha
        float t = Mathf.InverseLerp(maxDistance, minDistance, distance);
        float alpha = Mathf.Clamp01(t);

        SetAlpha(alpha);
    }

    void SetAlpha(float alpha)
    {
        Color color = sr.color;
        color.a = alpha;
        sr.color = color;
    }
}