using UnityEngine;
using UnityEngine.Rendering;               // URP/Built-in 共通
#if UNITY_RENDER_PIPELINE_UNIVERSAL
using UnityEngine.Rendering.Universal;
#endif

public class UnderwaterFX : MonoBehaviour
{
 public Volume underwaterVolume;        // Weight=0 で配置しておく
    public float fullFxDepth = 3f;         // これだけ沈んだら最大効果

    // [Header("Fog")]
    // public Color normalFogColor = Color.gray;
    // public float normalFogDensity = 0.0f;
    // public Color underwaterFogColor = new Color(0.10f, 0.45f, 0.55f);
    // public float underwaterFogDensity = 0.04f;

    [Header("Audio")]
    public AudioLowPassFilter lowPass;     // カメラに付けて割り当て
    public float minCutoff = 800f;         // 水中のこもり具合
    public float maxCutoff = 22000f;       // 通常

    [Header("Water Surface Culling")]
    public Camera cam;                     // メインカメラ
    public string waterSurfaceLayerName = "WaterSurface";

    // 既存の水判定（前の実装を流用）
    public bool _inWater;
    public float _waterLevel;

    int baseMask;
    int waterLayer;

    void Start()
    {
        if (!cam) cam = Camera.main;
        if (cam) baseMask = cam.cullingMask;
        waterLayer = LayerMask.NameToLayer(waterSurfaceLayerName);
        
    }

    void Update()
    {
        // 深さを0〜1に正規化
        float depth = Mathf.Max(0f, _waterLevel - transform.position.y);
        float tTarget = _inWater ? Mathf.Clamp01(depth / fullFxDepth) : 0f;

        // PostProcess の重み
        if (underwaterVolume)
            underwaterVolume.weight = Mathf.MoveTowards(underwaterVolume.weight, tTarget, Time.deltaTime * 3f);

        // Fog（Built-in/URP共通 API）
        // RenderSettings.fogColor   = Color.Lerp(normalFogColor,   underwaterFogColor,   tTarget);
        // RenderSettings.fogDensity = Mathf.Lerp(normalFogDensity, underwaterFogDensity, tTarget);

        // 音（こもらせる）
        if (lowPass)
            lowPass.cutoffFrequency = Mathf.Lerp(maxCutoff, minCutoff, tTarget);

        // 水面メッシュを隠す（カメラが水面の裏を見ないように）
        if (cam && waterLayer >= 0)
        {
            int withoutWater = baseMask & ~(1 << waterLayer);
            cam.cullingMask = tTarget > 0.01f ? withoutWater : baseMask;
        }
    }
   
}
