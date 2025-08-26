using UnityEngine;
using UnityEngine.UI;

public class PlayerStatus : MonoBehaviour
{
    [Header("Hunger System")]
    public int maxHunger = 3600;
    public int currentHunger;
    public float hungerDecreaseInterval = 1f;
    public int hungerDecreaseAmount = 1;
    private float hungerTimer;

    [Header("Dry System")] // 乾燥システムを復活
    public int maxDry = 3600;
    public int currentDry;
    public float dryDecreaseInterval = 1f;
    public int dryDecreaseAmount = 1;
    private float dryTimer;

    [Header("UI References")]
    public Image hungerSlider;
    public Image drySlider; // 乾燥度スライダーを復活

    void Start()
    {
        currentHunger = maxHunger;
        currentDry = maxDry; // 乾燥度を初期化
        
        if (hungerSlider != null)
        {
            hungerSlider.fillAmount = 1.0f;
            
        }
        else
        {
            
        }
        
        if (drySlider != null) // 乾燥度スライダーの設定
        {
            drySlider.fillAmount = 1.0f;
            
        }
        else
        {
            
        }
    }

    void Update()
    {
        UpdateHungerOverTime();
        UpdateDryOverTime(); // 乾燥度の更新を復活
    }

    void UpdateHungerOverTime()
    {
        hungerTimer += Time.deltaTime;
        if (hungerTimer >= hungerDecreaseInterval)
        {
            currentHunger -= hungerDecreaseAmount;
            hungerTimer = 0f;
            
            if (currentHunger < 0)
                currentHunger = 0;
            
            if (hungerSlider != null)
            {
                float fillAmount = (float)currentHunger / maxHunger;
                hungerSlider.fillAmount = fillAmount;

                
            }
        }
    }

    void UpdateDryOverTime() // 乾燥度を時間とともに減少させる
    {
        dryTimer += Time.deltaTime;
        if (dryTimer >= dryDecreaseInterval)
        {
            currentDry -= dryDecreaseAmount;
            dryTimer = 0f;
            
            if (currentDry < 0)
                currentDry = 0;
            
            if (drySlider != null)
            {
                float fillAmount = (float)currentDry / maxDry;
                drySlider.fillAmount = fillAmount;
                
                // デバッグログを追加
                
            }
            else
            {
                
            }
        }
    }

    public void IncreaseHunger(int amount)
    {
        currentHunger += amount;
        if (currentHunger > maxHunger)
            currentHunger = maxHunger;
            
        if (hungerSlider != null)
        {
            float fillAmount = (float)currentHunger / maxHunger;
            hungerSlider.fillAmount = fillAmount;
        }
    }

    public void IncreaseDry(int amount) // 乾燥度を回復させる
    {
        currentDry += amount;
        if (currentDry > maxDry)
            currentDry = maxDry;
            
        if (drySlider != null)
        {
            float fillAmount = (float)currentDry / maxDry;
            drySlider.fillAmount = fillAmount;
        }
    }

    public float GetHungerRatio()
    {
        return (float)currentHunger / maxHunger;
    }

    public float GetDryRatio() // 乾燥度の比率を取得
    {
        return (float)currentDry / maxDry;
    }

    public int GetCurrentHunger()
    {
        return currentHunger;
    }

    public int GetCurrentDry() // 現在の乾燥度を取得
    {
        return currentDry;
    }
}
