using UnityEngine;
using System.Collections;

public class CampFireController : MonoBehaviour
{
    [Header("CampFire Settings")]
    [SerializeField] GameObject activeFire; // 有効化される火のオブジェクト
    [SerializeField] bool isActive = false; // 現在の状態
    
    [Header("Cooking Settings")]
    [SerializeField] float cookingDistance = 2f; // 肉を焼く距離
    [SerializeField] float cookingTime = 10f; // 焼く時間（秒）
    [SerializeField] GameObject cookedMeatPrefab; // 焼けた肉のプレハブ
    
    [Header("Effects")]
    [SerializeField] ParticleSystem fireParticles;
    [SerializeField] AudioSource fireAudio;
    [SerializeField] Light fireLight;
    
    private bool isCooking = false; // 現在焼いているか
    private GameObject currentMeat = null; // 現在焼いている肉
    private float cookingTimer = 0f; // 焼くタイマー
    
    void Start()
    {
        SetActiveState(isActive);
    }
    
    void Update()
    {
        if (isActive && !isCooking)
        {
            Debug.Log("Checking for meat to cook");
            CheckForMeatToCook();
        }
        
        if (isCooking)
        {
            Debug.Log("Cooking meat");
            UpdateCooking();
        }
    }
    
    // 焼く肉を探す
    void CheckForMeatToCook()
    {
        Debug.Log("Checking for meat to cook 2");
        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, cookingDistance);
        
        foreach (Collider col in nearbyColliders)
        {
            Debug.Log("col: " + col.name);
            if (col.CompareTag("PrepareMeat"))
            {
                Debug.Log("Found meat to cook 2");
                StartCooking(col.gameObject);
                break;
            }
        }
    }
    
    // 肉を焼き始める
    void StartCooking(GameObject meat)
    {
        if (isCooking || meat == null) return;
        
        Debug.Log("Starting to cook meat!");
        isCooking = true;
        currentMeat = meat;
        cookingTimer = 0f;
        
        // 肉を火の上に固定
        meat.transform.SetParent(transform);
        meat.transform.position = transform.position + Vector3.up * 1f; // 火の上1単位
        
        // 肉の物理演算を停止
        Rigidbody meatRb = meat.GetComponent<Rigidbody>();
        if (meatRb != null)
        {
            meatRb.isKinematic = true;
            meatRb.useGravity = false;
        }
        
        // 肉のColliderを無効化
        Collider meatCollider = meat.GetComponent<Collider>();
        if (meatCollider != null)
        {
            meatCollider.enabled = false;
        }
        
        // 焼くエフェクトを開始
        StartCookingEffects();
    }
    
    // 焼く処理を更新
    void UpdateCooking()
    {
        if (currentMeat == null)
        {
            StopCooking();
            return;
        }
        
        cookingTimer += Time.deltaTime;
        
        // 焼き完了チェック
        if (cookingTimer >= cookingTime)
        {
            CompleteCooking();
        }
        
        // 焼き進捗をログ出力（デバッグ用）
        if (Mathf.FloorToInt(cookingTimer) % 2 == 0 && cookingTimer > 0)
        {
            Debug.Log($"Cooking progress: {cookingTimer:F1}/{cookingTime} seconds");
        }
    }
    
    // 焼き完了
    void CompleteCooking()
    {
        if (currentMeat == null) return;
        
        Debug.Log("Meat cooking completed!");
        
        // プレイヤーの位置を取得
        Transform player = FindObjectOfType<PlayerCarry>()?.transform;
        Vector3 spawnPosition = transform.position;
        
        if (player != null)
        {
            // プレイヤーの目の前に生成
            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            spawnPosition = player.position + directionToPlayer * -2f; // プレイヤーの2単位前
            spawnPosition.y = player.position.y + .2f; // プレイヤーの目の高さ
        }
        
        // 焼けた肉を生成
        if (cookedMeatPrefab != null)
        {
            GameObject cookedMeat = Instantiate(cookedMeatPrefab, spawnPosition, Quaternion.identity);
            Debug.Log($"Cooked meat spawned at: {spawnPosition}");
        }
        else
        {
            Debug.LogWarning("CookedMeatPrefab is not assigned!");
        }
        
        // 火の上に固定されている肉を破壊
        if (currentMeat != null)
        {
            Debug.Log("Destroying cooked meat from fire");
            Destroy(currentMeat);
            currentMeat = null;
        }
        
        // 焼く処理を停止
        StopCooking();
    }
    
    // 焼く処理を停止
    void StopCooking()
    {
        isCooking = false;
        currentMeat = null;
        cookingTimer = 0f;
        
        // 焼くエフェクトを停止
        StopCookingEffects();
        
        Debug.Log("Cooking stopped");
    }
    
    // 焼くエフェクトを開始
    void StartCookingEffects()
    {
        // 火のパーティクルを強化
        if (fireParticles != null)
        {
            var emission = fireParticles.emission;
            emission.rateOverTime = emission.rateOverTime.constant * 1.5f; // 1.5倍に強化
        }
        
        // 音を強化
        if (fireAudio != null)
        {
            fireAudio.pitch = 1.2f; // 音程を少し上げる
        }
        
        // 光を強化
        if (fireLight != null)
        {
            fireLight.intensity *= 1.3f; // 明度を1.3倍に
        }
    }
    
    // 焼くエフェクトを停止
    void StopCookingEffects()
    {
        // 火のパーティクルを元に戻す
        if (fireParticles != null)
        {
            var emission = fireParticles.emission;
            emission.rateOverTime = emission.rateOverTime.constant / 1.5f;
        }
        
        // 音を元に戻す
        if (fireAudio != null)
        {
            fireAudio.pitch = 1.0f;
        }
        
        // 光を元に戻す
        if (fireLight != null)
        {
            fireLight.intensity /= 1.3f;
        }
    }
    
    // CampFireを有効化
    public void Activate()
    {
        if (isActive) return;
        
        isActive = true;
        SetActiveState(true);
        
        Debug.Log("CampFire activated!");
        PlayActivationEffects();
    }
    
    // CampFireを無効化
    public void Deactivate()
    {
        if (!isActive) return;
        
        isActive = false;
        SetActiveState(false);
        
        // 焼いている場合は停止
        if (isCooking)
        {
            StopCooking();
        }
        
        Debug.Log("CampFire deactivated!");
        PlayDeactivationEffects();
    }
    
    // 状態を設定
    private void SetActiveState(bool active)
    {
        if (activeFire != null)
        {
            activeFire.SetActive(active);
        }
        
        if (fireParticles != null)
        {
            if (active)
            {
                fireParticles.Play();
            }
            else
            {
                fireParticles.Stop();
            }
        }
        
        if (fireAudio != null)
        {
            if (active)
            {
                fireAudio.Play();
            }
            else
            {
                fireAudio.Stop();
            }
        }
        
        if (fireLight != null)
        {
            fireLight.enabled = active;
        }
    }
    
    // 有効化エフェクトを再生
    private void PlayActivationEffects()
    {
        if (fireParticles != null) fireParticles.Play();
        if (fireAudio != null) fireAudio.Play();
        if (fireLight != null) fireLight.enabled = true;
    }
    
    // 無効化エフェクトを再生
    private void PlayDeactivationEffects()
    {
        if (fireParticles != null) fireParticles.Stop();
        if (fireAudio != null) fireAudio.Stop();
        if (fireLight != null) fireLight.enabled = false;
    }
    
    // 現在の状態を取得
    public bool IsActive() { return isActive; }
    public bool IsCooking() { return isCooking; }
    public float GetCookingProgress() { return cookingTimer / cookingTime; }
    
    // 手動で状態を切り替え（デバッグ用）
    [ContextMenu("Toggle CampFire")]
    public void ToggleCampFire()
    {
        if (isActive)
        {
            Deactivate();
        }
        else
        {
            Activate();
        }
    }
}
