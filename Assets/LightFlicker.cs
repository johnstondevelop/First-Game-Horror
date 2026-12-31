using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light lampLight;
    public Renderer fixture;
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


    void Start()
    {
        lampLight = GetComponentInChildren<Light>();
        fixture = GetComponentInChildren<Renderer>();

        seed = Random.Range(0f, 100f);
        timeUntilBurst = Random.Range(minTimeBetween, maxTimeBetween);
        fixtureMaterial = fixture.material;
        glowColor = fixtureMaterial.GetColor("_EmissionColor");
    }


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
            isOn = Mathf.PerlinNoise(Time.time * flickerSpeed, seed) > threshold;
        }
        lampLight.enabled = isOn;
        fixtureMaterial.SetColor("_EmissionColor", isOn ? glowColor : Color.black);
    }
}