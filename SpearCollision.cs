using UnityEngine;

public class SpearCollision : MonoBehaviour
{
    private bool isStuck = false;
    private Rigidbody spearRb;
    private Collider spearCollider;

    void Start()
    {
        spearRb = GetComponent<Rigidbody>();
        spearCollider = GetComponent<Collider>();
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("当たった");
            Debug.Log($"衝突したオブジェクト: {collision.gameObject.name}");
    Debug.Log($"衝突したオブジェクトのタグ: '{collision.gameObject.tag}'");
    Debug.Log($"期待するタグ: 'Wolf'");
        // 鹿との衝突を検知
        if (collision.gameObject.CompareTag("Wolf"))
        {
            Debug.Log("当たった 1");
            // StickSpearToDeer(collision);
            
            // 鹿のスクリプトに倒れる指示
            DeerController deerController = collision.gameObject.GetComponent<DeerController>();
            if (deerController != null)
            {
                deerController.FallDown();
            }
        }
     }

    void StickSpearToDeer(Collision collision)
    {
        isStuck = true;
        
        // 衝突点を取得
        ContactPoint contact = collision.contacts[0];
        Vector3 hitPoint = contact.point;
        Vector3 normal = contact.normal;
        
        // 槍の向きを衝突面の法線に合わせる（体の表面に垂直に刺さる）
        Quaternion stickRotation = Quaternion.LookRotation(normal);
        
        // 槍を鹿の子オブジェクトにする
        transform.SetParent(collision.transform);
        
        // 槍の位置を衝突点に設定（先端が体に刺さるように）
        transform.position = hitPoint;
        
        // 槍の向きを法線に垂直に設定（体の表面に対して垂直）
        transform.rotation = stickRotation;
        
        // 槍の先端が体に深く刺さるように、より内側に移動
        Vector3 spearDirection = transform.forward;
        float spearLength = GetSpearLength(); // 槍の長さを取得
        
        // 槍の先端が体の内側に深く刺さるように位置を調整
        Vector3 adjustedPosition = hitPoint + (normal * (spearLength * -0.3f)); // 70%程度内側に（深く刺さる）
        transform.position = adjustedPosition;
        
        // 槍の物理演算を停止
        if (spearRb != null)
        {
            spearRb.isKinematic = true;
            spearRb.linearVelocity = Vector3.zero;
            spearRb.angularVelocity = Vector3.zero;
        }
        
        // 槍のColliderを無効化（重複衝突を防ぐ）
        // if (spearCollider != null)
        // {
        //     spearCollider.enabled = false;
        // }
        
        // 鹿や狼の物理演算も停止（動きを固定）
        Rigidbody targetRb = collision.gameObject.GetComponent<Rigidbody>();
        if (targetRb != null)
        {
            targetRb.isKinematic = true;
            targetRb.linearVelocity = Vector3.zero;
            targetRb.angularVelocity = Vector3.zero;
        }
        
        // 鹿や狼の移動スクリプトを無効化
        DeerMoving deerMoving = collision.gameObject.GetComponent<DeerMoving>();
        // if (deerMoving != null)
        // {
        //     deerMoving.enabled = false;
        // }
        
        // 狼のColliderを無効化しない（持ち運びのために残す）
        // Collider targetCollider = collision.gameObject.GetComponent<Collider>();
        // if (targetCollider != null)
        // {
        //     targetCollider.enabled = false;
        //     Debug.Log($"Target collider disabled for {collision.gameObject.name}");
        // }
        
        Debug.Log($"Spear stuck to {collision.gameObject.name} at point: {hitPoint}, adjusted position: {adjustedPosition}");
    }

    // 槍の長さを取得するヘルパーメソッド
    private float GetSpearLength()
    {
        // 槍のColliderから長さを推定
        if (spearCollider != null)
        {
            if (spearCollider is CapsuleCollider)
            {
                CapsuleCollider capsule = spearCollider as CapsuleCollider;
                return capsule.height;
            }
            else if (spearCollider is BoxCollider)
            {
                BoxCollider box = spearCollider as BoxCollider;
                return Mathf.Max(box.size.x, box.size.y, box.size.z);
            }
        }
        
        // デフォルト値
        return 2f;
    }

    // 槍を引き抜く（必要に応じて）
    public void RemoveSpear()
    {
        if (isStuck)
        {
            isStuck = false;
            transform.SetParent(null);
            
            // 物理演算を再有効化
            if (spearRb != null)
            {
                spearRb.isKinematic = false;
            }
            
            // Colliderを再有効化
            if (spearCollider != null)
            {
                spearCollider.enabled = true;
            }
            
        }
    }

    // 刺さっているかどうか
    public bool IsStuck()
    {
        return isStuck;
    }
}
