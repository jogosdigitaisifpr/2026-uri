using UnityEngine;

public class ElectricPulse : MonoBehaviour
{
    public RectTransform[] points;
    public float speed = 300f;

    [Header("Pulso")]
    public float minScale = 0.7f;
    public float maxScale = 1.4f;
    public float pulseSpeed = 8f;

    private int currentPoint = 0;

    void Start()
    {
        if (points != null && points.Length > 0)
        {
            transform.position = points[0].position;
        }
    }

    void Update()
    {
        if (points == null || points.Length < 2)
            return;

        // Movimento
        RectTransform target = points[currentPoint];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // Quando chegar ao ponto
        if (transform.position == target.position)
        {
            currentPoint++;

            if (currentPoint >= points.Length)
            {
                currentPoint = 0;
            }
        }

        // Pulso
        float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;

        float scale = Mathf.Lerp(
            minScale,
            maxScale,
            pulse
        );

        transform.localScale = Vector3.one * scale;
    }
}