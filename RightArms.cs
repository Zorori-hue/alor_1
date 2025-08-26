using UnityEngine;

public class RightArms : MonoBehaviour
{
    [Header("Spear Settings")]
    public Transform leftHandTransform;
    public float throwForce = 100000f;        // 投げる力
    public float throwUpwardForce = -10000f;   // 上向きの力
    public KeyCode throwKey = KeyCode.Z; // 投げるキー（Tキー）
    
    private GameObject currentSpear;
    private bool isEquipping = false; // 装備中フラグ

    void Start()
    {
        // 左手のTransformが設定されているかチェック
        if (leftHandTransform == null)
        {
            // 自動的に左手を探す
            Transform leftHand = transform.Find("Left_Hand");
            if (leftHand != null)
            {
                leftHandTransform = leftHand;
            }
        }
        
        
    }

    void Update()
    {
        // Updateが呼ばれているかチェック
        if (Time.frameCount % 60 == 0) // 60フレームごとにログ
        {
            
        }
        
        // 槍を投げる処理
        if (currentSpear != null && Input.GetKeyDown(KeyCode.Z))
        {
            
            ThrowSpear();
        }
        
        
    }

    public void PickUpSpear(GameObject spearPrefab) 
    {
        if (isEquipping)
        {
            
            return;
        }

        
        
        isEquipping = true;

        if (currentSpear != null)
        {
            
            Destroy(currentSpear);
        } 
        
        // 新しい槍を生成（親を指定しない）
        currentSpear = Instantiate(spearPrefab);
        
        
        // 左手の子オブジェクトとして設定
        currentSpear.transform.SetParent(leftHandTransform, false);
        
        
        // 位置と回転を設定
        currentSpear.transform.localPosition = Vector3.zero;
        
        // 槍の向きを正しく設定（先端が前方を向くように）
        currentSpear.transform.localRotation = Quaternion.identity; // 基本回転
        
        // 必要に応じて追加の回転を適用
        currentSpear.transform.Rotate(0, 180f, 90f); // Z軸で180度回転（先端が前方を向くように）
        
        // 槍が正しく配置されたか確認
        

        // 槍の物理演算を無効化（装備中）
        Rigidbody spearRb = currentSpear.GetComponent<Rigidbody>();
        if (spearRb != null)
        {
            spearRb.isKinematic = true;
            
        }

        // 槍のColliderを無効化（装備中）
        Collider spearCollider = currentSpear.GetComponent<Collider>();
        if (spearCollider != null)
        {
            spearCollider.enabled = false;
            
        }

        isEquipping = false;
        
        // 槍の状態を定期的にチェック
        StartCoroutine(CheckSpearStatus());
    }

    // 槍を投げる
    public void ThrowSpear()
    {
        if (currentSpear == null) return;

        // 投げるアニメーションを再生
        Animator playerAnimator = GetComponent<Animator>();
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("ThrowTrigger");
            Debug.Log("Throw animation triggered!");
        }
        else
        {
            Debug.LogWarning("Player Animator not found!");
        }

        // 2秒後に実際の投げる処理を実行
        StartCoroutine(DelayedThrow(1.5f));
    }

    // 遅延して投げるコルーチン
    private System.Collections.IEnumerator DelayedThrow(float delay)
    {
        Debug.Log($"Waiting {delay} seconds before throwing spear...");
        yield return new WaitForSeconds(delay); // ← UnityEngineのWaitForSecondsを使用
        
        Debug.Log("Executing delayed throw!");
        ExecuteThrow();
    }

    // 実際の投げる処理
    private void ExecuteThrow()
    {
        if (currentSpear == null) return;

        currentSpear.transform.SetParent(null);
        
        // 投げる方向を計算（プレイヤーの前方方向）
        Vector3 baseDirection = transform.forward; // プレイヤーの向いている方向
        
        // 放射状に飛ばすためのランダムな角度を追加
        float randomAngleX = Random.Range(-15f, 15f); // X軸方向のランダム角度（-15度～15度）
        float randomAngleY = Random.Range(-15f, 15f); // Y軸方向のランダム角度（-15度～15度）
        
        // ランダムな回転を適用
        Quaternion randomRotation = Quaternion.Euler(randomAngleX, randomAngleY, 0f);
        Vector3 throwDirection = randomRotation * baseDirection;
        
        // 槍の物理演算を有効化
        Rigidbody spearRb = currentSpear.GetComponent<Rigidbody>();
        if (spearRb != null)
        {
            spearRb.isKinematic = false;
            spearRb.useGravity = true;
            spearRb.linearDamping = 0.5f;
            spearRb.angularDamping = 0.5f;
            
            Vector3 throwVelocity = throwDirection * throwForce + Vector3.up * throwUpwardForce;
            spearRb.linearVelocity = throwVelocity;
            
            Debug.Log($"Base direction: {baseDirection}");
            Debug.Log($"Random angles: X={randomAngleX}, Y={randomAngleY}");
            Debug.Log($"Final throw direction: {throwDirection}");
            Debug.Log($"Spear thrown with velocity: {throwVelocity}");
        }

        Collider spearCollider = currentSpear.GetComponent<Collider>();
        if (spearCollider != null)
        {
            spearCollider.enabled = true;
            spearCollider.isTrigger = false;
        }

        if (spearRb != null)
        {
            currentSpear.transform.rotation = Quaternion.LookRotation(throwDirection);
            currentSpear.transform.Rotate(0, 0, 180f); // Z軸で180度回転（先端が前方を向くように）
            // spearRb.angularVelocity = Random.insideUnitSphere * 3f; // User commented this out
        }

        currentSpear = null;
        
        Debug.Log("Spear thrown successfully!");
        Debug.Log("Spear should remain in the scene");
        
        // 1秒後にAnimatorをリセット
        StartCoroutine(DelayedAnimatorReset(2f));
        
        StartCoroutine(CheckThrownSpear());
    }

    // 遅延してAnimatorをリセット
    private System.Collections.IEnumerator DelayedAnimatorReset(float delay)
    {
        Debug.Log($"Waiting {delay} seconds before resetting animator...");
        yield return new WaitForSeconds(delay);
        
        Debug.Log("Resetting animator after delay");
        ResetAnimatorAfterThrow();
    }

    // 投げ終わった後にAnimatorをリセットするメソッド
    private void ResetAnimatorAfterThrow()
    {
        Animator playerAnimator = GetComponent<Animator>();
        if (playerAnimator != null)
        {
            // ThrowTriggerをリセット
            playerAnimator.ResetTrigger("ThrowTrigger");
            Debug.Log("ThrowTrigger reset");
            
            // 元のステート（Idle Walk Run Blend 0）に戻す
            playerAnimator.Play("Idle Walk Run Blend 0");
            Debug.Log("Animator returned to Idle Walk Run Blend 0 state");
        }
        else
        {
            Debug.LogWarning("Player Animator not found for reset!");
        }
    }

    // 槍の状態を定期的にチェック
    System.Collections.IEnumerator CheckSpearStatus()
    {
        while (currentSpear != null)
        {
            yield return new WaitForSeconds(0.5f); // ← UnityEngineのWaitForSecondsを使用
            
            if (currentSpear == null)
            {
                Debug.Log("Spear was destroyed or lost");
                break;
            }
            
            Debug.Log($"Spear status - Position: {currentSpear.transform.position}, Parent: {currentSpear.transform.parent}");
        }
    }

    // 槍が存在するかチェック
    public bool HasSpear()
    {
        return currentSpear != null;
    }

    // 槍を取得
    public GameObject GetCurrentSpear()
    {
        return currentSpear;
    }

    // 槍を手放す
    public void DropSpear()
    {
        if (currentSpear != null)
        {
            
            Destroy(currentSpear);
            currentSpear = null;
        }
    }

    // 投げた槍の状態を確認
    System.Collections.IEnumerator CheckThrownSpear()
    {
        yield return new WaitForSeconds(1f); // ← UnityEngineのWaitForSecondsを使用
        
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


// 0.7秒後に実際の投げる処理を実行
