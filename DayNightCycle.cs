using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light directionalLight;
    public float fullDayLength = 120f; // 1日の秒数
    [Range(0,1)]
    public float currentTimeOfDay = 0; // 0～1(0=0時、0.5=正午)

    private float timeRate;

    void Start()
    {
        timeRate = 1f / fullDayLength;
    }

    void Update()
    {
        currentTimeOfDay += timeRate * Time.deltaTime;
        if (currentTimeOfDay >= 1) currentTimeOfDay = 0;

        UpdateLighting(currentTimeOfDay);
    }

    void UpdateLighting(float time)
    {
        float sunAngle = time * 360f - 90f;
        directionalLight.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0);

        // 色補正の簡単例
        if (time < 0.23f || time > 0.75f)
            directionalLight.color = Color.Lerp(Color.black, Color.orange, 0.5f); // 夜か朝夕
        else if (time < 0.25f)
            directionalLight.color = Color.Lerp(Color.orange, Color.white, (time - 0.23f) / 0.02f); // 朝日
        else
            directionalLight.color = Color.white; // 昼
    }
    
}
