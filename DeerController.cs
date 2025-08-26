using UnityEngine;

public class DeerController : MonoBehaviour
{
    [Header("Deer Settings")]
    public bool isDead = false;
    public bool canBeCarried = false;
    public bool isBeingProcessed = false; // ← 追加
    
    // 必要なコンポーネントの参照
    private Rigidbody deerRb;
    private Collider deerCollider;
    private DeerMoving deerMoving;
    
    void Start()
    {
        // コンポーネントを取得
        deerRb = GetComponent<Rigidbody>();
        deerCollider = GetComponent<Collider>();
        deerMoving = GetComponent<DeerMoving>();
    }
    
    public void FallDown()
    {
        Debug.Log("DeerController FallDown called");
        
        isDead = true;
        canBeCarried = true;
        
        // 簡易的ならアニメーションをトリガー
        GetComponent<Animator>().ResetTrigger("Fall");
        GetComponent<Animator>().SetTrigger("Fall");
        
        // 物理演算を停止
        if (deerRb != null)
        {
            deerRb.isKinematic = true;
            deerRb.useGravity = false;
        }
        
        
    }

    // プレイヤーが持ち運び開始
    public void BeginCarrying(Transform playerHand)
    {
        if (!canBeCarried) return;
        
        Debug.Log("Deer being carried by player");
        
        // プレイヤーの手の子オブジェクトにする
        transform.SetParent(playerHand);
        
        // 位置と回転を調整
        transform.localPosition = Vector3.zero;
        
        // 狼をプレイヤーの体に対して平行になるように回転
        // プレイヤーの前方方向に狼の長軸を合わせる
        transform.localRotation = Quaternion.Euler(180f, 90f, -180f); // Z軸で90度回転
        transform.localPosition = new Vector3(0f, 0f, .8f);
        
        // StarterAssetsThirdPersonのAnimatorのCarry LayerのWeightを1にする
        Animator playerAnimator = playerHand.GetComponentInParent<Animator>();
        if (playerAnimator != null)
        {
            // Carry LayerのWeightを1に設定
            playerAnimator.SetLayerWeight(playerAnimator.GetLayerIndex("Carry Layer"), 1f);
            Debug.Log("Carry Layer Weight set to 1");
        }
        
        // 物理演算を完全に停止
        if (deerRb != null)
        {
            deerRb.isKinematic = true;
            deerRb.useGravity = false;
        }
    }

    // プレイヤーが持ち運び終了
    public void StopCarrying()
    {
        Debug.Log("Deer dropped by player");
        
        // プレイヤーのアニメーションを通常状態に戻す
        Transform playerHand = transform.parent;
        if (playerHand != null)
        {
            Animator playerAnimator = playerHand.GetComponentInParent<Animator>();
            if (playerAnimator != null)
            {
                // Carry LayerのWeightを0に設定
                playerAnimator.SetLayerWeight(playerAnimator.GetLayerIndex("Carry Layer"), 0f);
                Debug.Log("Carry Layer Weight set to 0");
            }
        }
        
        // 親から切り離す
        transform.SetParent(null);
        
        // 地面に配置（少し浮かせる）
        Vector3 groundPosition = transform.position;
        groundPosition.y = 0f; // 地面から1単位浮かせる
        transform.position = groundPosition;
        
        // 物理演算を再開
        if (deerRb != null)
        {
            deerRb.isKinematic = false;
            deerRb.useGravity = false;
        }
    }
    
    // 鹿が生きているかチェック
    public bool IsAlive()
    {
        return !isDead;
    }
    
    // 持ち運び可能かチェック
    public bool CanBeCarried()
    {
        return canBeCarried;
    }

    // 処理中かチェック
    public bool IsBeingProcessed()
    {
        return isBeingProcessed;
    }
    
    // 処理中フラグを設定
    public void SetBeingProcessed(bool processing)
    {
        isBeingProcessed = processing;
    }
}
