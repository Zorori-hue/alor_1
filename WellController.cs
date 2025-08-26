using UnityEngine;

public class WellController : MonoBehaviour
{
    private bool playerInRange = false;
    public int dryRecoveryAmount = 1200; // 乾燥度回復量
    
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("井戸の範囲に入りました");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("井戸の範囲から出ました");
        }
    }

    void Update()
    {
        if(playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            DrinkWaterFromWell();
        }
    }

    void DrinkWaterFromWell()
    {
        Debug.Log("井戸から水を飲んだ！");
        
        // PlayerStatusを取得して乾燥度を回復
        PlayerStatus playerStatus = FindObjectOfType<PlayerStatus>();
        if (playerStatus != null)
        {
            playerStatus.IncreaseDry(dryRecoveryAmount);
            Debug.Log($"乾燥度を{dryRecoveryAmount}回復しました！現在の乾燥度: {playerStatus.GetCurrentDry()}");
        }
        else
        {
            Debug.LogError("PlayerStatus component not found!");
        }
        
        // 進捗管理に通知
        GameProgressTracker progressTracker = FindObjectOfType<GameProgressTracker>();
        if (progressTracker != null)
        {
            progressTracker.OnWaterDrunk();
            Debug.Log("井戸から水を飲んだ進捗を記録しました");
        }
        else
        {
            Debug.LogWarning("GameProgressTrackerが見つかりません");
        }
    }
}
