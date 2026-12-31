using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light lampLight;
    public Renderer Fixture;
    public float flickerSpeed = 8f;
    public float threshold = 0.35f;
    public float minTimeBetween = 3f;
    public float maxTimeBetween = 8f;
    public float burstLength = 1.2f;

    private float seed;
    private float timeUntilBurst;
    private float burstTimeLeft = 0f;
    private Material fixtureMaterial;
    private Color glowColor;


    void Update()
    {
        bool isOn = true;

        timeUntilBurst -= Time.deltaTime;

        if (timeUntilBurst <= 0f)
        {
            burstTimeLeft = burstLength;
            timeUntilBurst = Random.Range(minTimeBetween, maxTimeBetween);
        }
        else if (burstTimeLeft > 0f)
        {
            burstTimeLeft -= Time.deltaTime;
            isOn = Mathf.PerlinNoise(0f, seed) > threshold;
        }
        lampLight.enabled = isOn;
        fixtureMaterial.SetColor("_EmissionColor", isOn ? glowColor : Color.black);
    }
}