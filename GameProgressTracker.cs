using UnityEngine;
using UnityEngine.Playables;

public class GameProgressTracker : MonoBehaviour
{
    public static GameProgressTracker Instance;
    
    [Header("進捗条件")]
    public bool hasDrunkWater = false;  // 井戸から水を飲んだか
    public int foodItemsCollected = 0;  // 食料アイテムの収集数
    
    [Header("UI References")]
    public GameObject progressTypeWriterUI;  // 進捗達成時のタイプライターUI
    public PlayableDirector progressTimeline;  // 進捗達成時のタイムライン
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void OnWaterDrunk()
    {
        hasDrunkWater = true;
        Debug.Log("=== 井戸から水を飲んだ進捗を記録 ===");
        Debug.Log($"hasDrunkWater: false → {hasDrunkWater}");
        Debug.Log($"現在の食料収集数: {foodItemsCollected}");
        CheckProgress();
    }
    
    public void OnFoodCollected()
    {
        foodItemsCollected++;
        Debug.Log("=== 食料アイテム収集進捗を記録 ===");
        Debug.Log($"食料収集数: {foodItemsCollected - 1} → {foodItemsCollected}");
        Debug.Log($"井戸から水を飲んだ: {hasDrunkWater}");
        CheckProgress();
    }
    
    void CheckProgress()
    {
        Debug.Log("=== 進捗チェック ===");
        Debug.Log($"条件1: 井戸から水を飲んだ = {hasDrunkWater}");
        Debug.Log($"条件2: 食料収集数 >= 5 = {foodItemsCollected} >= 5 = {foodItemsCollected >= 5}");
        
        if (hasDrunkWater && foodItemsCollected >= 5)
        {
            Debug.Log("🎉 進捗達成！両方の条件を満たしました！");
            Debug.Log("🎉 タイムラインを開始します");
            StartProgressSequence();
        }
        else
        {
            Debug.Log("⚠️ まだ進捗条件を満たしていません");
            if (!hasDrunkWater)
                Debug.Log("  - 井戸から水を飲む必要があります");
            if (foodItemsCollected < 5)
                Debug.Log($"  - 食料をあと{5 - foodItemsCollected}個収集する必要があります");
        }
    }
    
    void StartProgressSequence()
    {
        // タイプライターUIを表示
        if (progressTypeWriterUI != null)
        {
            progressTypeWriterUI.SetActive(true);
            Debug.Log("進捗達成時のタイプライターUIを表示しました");
        }
        else
        {
            Debug.LogWarning("progressTypeWriterUIが設定されていません");
        }
        
        // タイムラインを再生
        if (progressTimeline != null)
        {
            progressTimeline.Play();
            Debug.Log("進捗達成時のタイムラインを開始しました");
        }
        else
        {
            Debug.LogWarning("progressTimelineが設定されていません");
        }
    }
}













