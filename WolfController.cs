using UnityEngine;

public class WolfController : MonoBehaviour
{
    [Header("Wolf Settings")]
    public bool isDead = false;
    public bool canBeCarried = false;
    
    private Rigidbody wolfRb;
    private Collider wolfCollider;
    private DeerMoving wolfMoving;
    
    void Start()
    {
        wolfRb = GetComponent<Rigidbody>();
        wolfCollider = GetComponent<Collider>();
        wolfMoving = GetComponent<DeerMoving>();
    }
    
    public void FallDown()
    {
        Debug.Log("Wolf is falling down!");
        
        isDead = true;
        canBeCarried = true;
        
        // アニメーターがあれば倒れるアニメーションを再生
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Fall");
        }
        
        // 物理演算を停止
        if (wolfRb != null)
        {
            wolfRb.isKinematic = true;
            wolfRb.useGravity = false;
        }
        
        // 移動スクリプトを無効化
        if (wolfMoving != null)
        {
            wolfMoving.enabled = false;
        }
        
        // Colliderを無効化
        if (wolfCollider != null)
        {
            wolfCollider.enabled = false;
        }
        
        // 狼を「持ち運び可能」状態にする
        gameObject.layer = LayerMask.NameToLayer("Carryable"); // 必要に応じてレイヤーを変更
        
        Debug.Log("Wolf is now dead and can be carried!");
    }
    
    // プレイヤーが持ち運び開始
    public void StartCarrying(Transform playerHand)
    {
        if (!canBeCarried) return;
        
        Debug.Log("Wolf being carried by player");
        
        // プレイヤーの手の子オブジェクトにする
        transform.SetParent(playerHand);
        
        // 位置と回転を調整
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        
        // 物理演算を完全に停止
        if (wolfRb != null)
        {
            wolfRb.isKinematic = true;
            wolfRb.useGravity = false;
        }
    }
    
    // プレイヤーが持ち運び終了
    public void StopCarrying()
    {
        Debug.Log("Wolf dropped by player");
        
        // 親から切り離す
        transform.SetParent(null);
        
        // 地面に配置
        Vector3 groundPosition = transform.position;
        groundPosition.y = 0.5f; // 地面から少し上
        transform.position = groundPosition;
        
        // 物理演算を再開（重力は無効のまま）
        if (wolfRb != null)
        {
            wolfRb.isKinematic = false;
            wolfRb.useGravity = false;
        }
    }
    
    // 狼が生きているかチェック
    public bool IsAlive()
    {
        return !isDead;
    }
    
    // 持ち運び可能かチェック
    public bool CanBeCarried()
    {
        return canBeCarried;
    }
} 