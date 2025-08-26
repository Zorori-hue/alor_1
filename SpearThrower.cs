using UnityEngine;

public class SpearThrower : MonoBehaviour
{
    [Header("Spear Settings")]
    [SerializeField] Transform spearMount;    // 手ボーンの子
    [SerializeField] Rigidbody spearRb;
    [SerializeField] Transform aimRef;        // ねらう方向（カメラ前方 or 体のforward）
    
    [Header("Throw Settings")]
    [SerializeField] float throwSpeed = 28f;  // 投げる速度
    [SerializeField] float rotationSpeed = 15f; // 回転速度
    
    [Header("References")]
    [SerializeField] GameObject spearPrefab;  // 槍のプレハブ
    
    private GameObject currentSpear;
    
    void Start()
    {
        // 初期設定
        if (spearMount == null)
        {
            Debug.LogError("SpearMount is not assigned!");
        }
        
        if (aimRef == null)
        {
            // aimRefが設定されていない場合は、このオブジェクトのforwardを使用
            aimRef = transform;
        }
    }
    
    // 投げる準備（アニメーションイベントから呼び出し）
    public void PrepThrow()
    {
        if (currentSpear == null) return;
        
        Debug.Log("Preparing throw - adjusting spear direction");
        
        // 槍の向きを "投げ方向" に合わせる（+Z が先端になる前提）
        Vector3 fwd = (aimRef ? aimRef.forward : transform.forward);
        spearMount.rotation = Quaternion.LookRotation(fwd, Vector3.up);
        
        Debug.Log($"Spear direction adjusted to: {fwd}");
    }
    
    // 投げる（アニメーションイベントから呼び出し）
    public void Throw()
    {
        if (currentSpear == null) return;
        
        Debug.Log("Throwing spear!");
        
        // 槍を親から切り離す
        spearRb.transform.SetParent(null);
        spearRb.isKinematic = false;
        spearRb.useGravity = true;
        
        // 投げる方向を取得
        Vector3 fwd = (aimRef ? aimRef.forward : transform.forward);
        
        // 速度を適用
        spearRb.linearVelocity = fwd * throwSpeed;
        
        // 軽く回転（好みで）
        spearRb.angularVelocity = spearRb.transform.right * rotationSpeed;
        
        // 槍のColliderを有効化
        Collider spearCollider = currentSpear.GetComponent<Collider>();
        if (spearCollider != null)
        {
            spearCollider.enabled = true;
            spearCollider.isTrigger = false;
        }
        
        // 投げた槍の状態をログ出力
        Debug.Log($"Spear thrown with velocity: {spearRb.linearVelocity}");
        Debug.Log($"Spear angular velocity: {spearRb.angularVelocity}");
        
        // 現在の槍の参照をクリア
        currentSpear = null;
        
        // 投げた槍の確認を開始
        StartCoroutine(CheckThrownSpear());
    }
    
    // 槍を装備
    public void EquipSpear(GameObject spear)
    {
        if (spearMount == null) return;
        
        currentSpear = spear;
        spearRb = spear.GetComponent<Rigidbody>();
        
        // 槍をSpearMountの子にする
        spear.transform.SetParent(spearMount);
        spear.transform.localPosition = Vector3.zero;
        spear.transform.localRotation = Quaternion.identity;
        
        // 槍の物理演算を停止
        if (spearRb != null)
        {
            spearRb.isKinematic = true;
            spearRb.useGravity = false;
        }
        
        // 槍のColliderを無効化
        Collider spearCollider = spear.GetComponent<Collider>();
        if (spearCollider != null)
        {
            spearCollider.enabled = false;
        }
        
        Debug.Log("Spear equipped to SpearMount");
    }
    
    // 投げた槍を確認
    private System.Collections.IEnumerator CheckThrownSpear()
    {
        yield return new WaitForSeconds(1f);
        
        // 投げた槍を探す
        GameObject[] spears = GameObject.FindGameObjectsWithTag("Spear");
        Debug.Log($"Found {spears.Length} spears in scene");
        
        foreach (GameObject spear in spears)
        {
            Rigidbody spearRb = spear.GetComponent<Rigidbody>();
            if (spearRb != null)
            {
                Debug.Log($"Spear {spear.name} - Velocity: {spearRb.linearVelocity}, IsKinematic: {spearRb.isKinematic}");
            }
        }
    }
} 