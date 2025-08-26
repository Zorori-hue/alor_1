using UnityEngine;
using System.Collections;

public class PlayerCarry : MonoBehaviour
{
    [Header("Carry Settings")]
    public KeyCode carryKey = KeyCode.E; // 持ち運びキー
    public float carryDistance = 5f; // 持ち運び可能な距離
    public Transform carryPoint; // 持ち運び位置（プレイヤーの手など）
    
    [Header("Knife Settings")]
    public KeyCode knifeKey = KeyCode.C; // ナイフ使用キー
    public float knifeUseDistance = 2f; // ナイフ使用可能な距離
    
    [Header("Axe Settings")]
    public KeyCode axeKey = KeyCode.C; // 斧使用キー（Cキー）
    public float axeUseDistance = 2f; // 斧使用可能な距離
    
    [Header("Meat Settings")] // ← 追加
    [SerializeField] GameObject meatsPrefab; // ← このフィールドを追加
    
    [Header("Knife Equipment")] // ← 追加
    [SerializeField] Transform rightHandTransform; // 右手のTransform
    [SerializeField] GameObject knifePrefab; // ナイフのプレハブ
    
    [Header("Axe Equipment")] // ← 追加
    [SerializeField] Transform leftHandTransform; // 左手のTransform（または別の手）
    [SerializeField] GameObject axePrefab; // Axeのプレハブ
    
    [Header("Shovel Equipment")] // ← 追加
    [SerializeField] GameObject shovelPrefab; // Shovelのプレハブ
    
    [Header("Wood Settings")] // ← 追加
    [SerializeField] GameObject woodPrefab; // Woodのプレハブ
    
    [Header("TreeFire Equipment")] // ← 追加
    [SerializeField] GameObject treeFirePrefab; // TreeFireのプレハブ
    
    [Header("CampFire Settings")] // ← 追加
    public float campFireActivationDistance = 3f; // CampFireを有効化する距離
    
    [Header("Sleep Settings")] // ← 追加
    public KeyCode sleepKey = KeyCode.F; // 睡眠キー
    public bool isSleeping = false; // 睡眠中かどうか
    public float sleepDuration = 8f; // 睡眠時間（秒）
    
    private DeerController carriedWolf = null;
    private bool isCarrying = false;
    private bool hasKnife = false; // ナイフを持っているか
    private bool hasAxe = false; // ← 追加
    private bool hasTreeFire = false; // ← 追加
    private bool hasPrepareMeat = false; // ← 追加
    private bool hasShovel = false; // ← 追加：shovelを持っているか
    private GameObject equippedKnife = null; // 装備中のナイフ
    private GameObject equippedAxe = null; // ← 追加
    private GameObject equippedTreeFire = null; // ← 追加
    private GameObject equippedPrepareMeat = null; // ← 追加
    private GameObject equippedShovel = null; // ← 追加：装備中のshovel
    
    void Update()
    {
        if (Input.GetKeyDown(carryKey))
        {
            if (isCarrying)
            {
                Debug.Log("持ち運びを終了");
                DropWolf();
            }
            else
            {
                Debug.Log("持ち運びを開始");
                TryPickUpWolf();
            }
        }
        
        // ナイフ使用キー
        if (Input.GetKeyDown(knifeKey) && hasKnife)
        {
            TryUseKnifeOnWolf();
        }
        
        // 斧使用キー（斧を持っている時のみ）
        if (Input.GetKeyDown(axeKey) && hasAxe)
        {
            Debug.Log("Attempting to use axe on tree");
            TryUseAxeOnTree();
        }
        
        // 木のCollider状態を定期的に確認（デバッグ用）
        if (Time.frameCount % 300 == 0) // 5秒ごと（60FPS × 5秒）
        {
            Debug.Log("=== 木のCollider状態確認 ===");
            GameObject[] allObjects = FindObjectsOfType<GameObject>();
            int treeCount = 0;
            foreach (GameObject obj in allObjects)
            {
                if (obj.CompareTag("Tree"))
                {
                    treeCount++;
                    Collider objCollider = obj.GetComponent<Collider>();
                    if (objCollider != null)
                    {
                        float distance = Vector3.Distance(transform.position, obj.transform.position);
                        Debug.Log($"木の状態: {obj.name}");
                        Debug.Log($"  - 距離: {distance:F2}");
                        Debug.Log($"  - Collider有効: {objCollider.enabled}");
                        Debug.Log($"  - IsTrigger: {objCollider.isTrigger}");
                        Debug.Log($"  - Colliderサイズ: {objCollider.bounds.size}");
                        Debug.Log($"  - Collider中心: {objCollider.bounds.center}");
                        
                        // Rigidbodyの状態も確認
                        Rigidbody rb = obj.GetComponent<Rigidbody>();
                        if (rb != null)
                        {
                            Debug.Log($"  - IsKinematic: {rb.isKinematic}");
                            Debug.Log($"  - UseGravity: {rb.useGravity}");
                            Debug.Log($"  - Mass: {rb.mass}");
                            Debug.Log($"  - Drag: {rb.linearDamping}");
                        }
                        else
                        {
                            Debug.Log($"  - Rigidbodyなし");
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"木にColliderがありません: {obj.name}");
                    }
                }
            }
            Debug.Log($"シーン内の木の総数: {treeCount}");
            Debug.Log("=== 木のCollider状態確認完了 ===");
        }
        
        // CampFireの有効化チェック（TreeFireを持っている時）
        if (hasTreeFire)
        {
            CheckCampFireActivation();
        }
        
        // 睡眠キー
        if (Input.GetKeyDown(sleepKey) && !isSleeping)
        {
            StartSleep();
        }
    }
    
    // 睡眠を開始
    void StartSleep()
    {
        if (isSleeping) return;
        
        isSleeping = true;
        Debug.Log("睡眠を開始しました");
        
        // プレイヤーの移動を無効化
        DisablePlayerMovement();
        
        // Sleepアニメーションを再生
        PlaySleepAnimation();
        
        // 睡眠時間後に起床
        StartCoroutine(SleepRoutine());
    }
    
    // 睡眠のコルーチン
    IEnumerator SleepRoutine()
    {
        yield return new WaitForSeconds(sleepDuration);
        
        // 睡眠終了
        WakeUp();
    }
    
    // 起床処理
    void WakeUp()
    {
        isSleeping = false;
        Debug.Log("起床しました");
        
        // プレイヤーの移動を有効化
        EnablePlayerMovement();
        
        // Sleepアニメーションを停止
        StopSleepAnimation();
        
        // 時間を進める（夜を過ぎさせる）
        AdvanceTime();
    }
    
    // プレイヤーの移動を無効化
    void DisablePlayerMovement()
    {
        // プレイヤーの移動コンポーネントを無効化
        MonoBehaviour[] movementScripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in movementScripts)
        {
            if (script.GetType().Name.Contains("Controller") || 
                script.GetType().Name.Contains("Movement") ||
                script.GetType().Name.Contains("Input"))
            {
                if (script != this) // 自分自身は除外
                {
                    script.enabled = false;
                }
            }
        }
    }
    
    // プレイヤーの移動を有効化
    void EnablePlayerMovement()
    {
        // プレイヤーの移動コンポーネントを有効化
        MonoBehaviour[] movementScripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour script in movementScripts)
        {
            if (script.GetType().Name.Contains("Controller") || 
                script.GetType().Name.Contains("Movement") ||
                script.GetType().Name.Contains("Input"))
            {
                if (script != this) // 自分自身は除外
                {
                    script.enabled = true;
                }
            }
        }
    }
    
    // Sleepアニメーションを再生
    void PlaySleepAnimation()
    {
        Animator playerAnimator = GetComponent<Animator>();
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("Sleep");
            Debug.Log("Sleepアニメーションを開始しました");
        }
        else
        {
            Debug.LogWarning("プレイヤーのAnimatorが見つかりません");
        }
    }
    
    // Sleepアニメーションを停止
    void StopSleepAnimation()
    {
        Animator playerAnimator = GetComponent<Animator>();
        if (playerAnimator != null)
        {
            playerAnimator.ResetTrigger("Sleep");
            Debug.Log("Sleepアニメーションを停止しました");
        }
    }
    
    // 時間を進める（夜を過ぎさせる）
    void AdvanceTime()
    {
        // DayNightCycleを探して時間を進める
        DayNightCycle dayNightCycle = FindObjectOfType<DayNightCycle>();
        if (dayNightCycle != null)
        {
            // 現在の時間を取得して、夜の時間を過ぎさせる
            // 夜の時間（0.75～1.0 または 0.0～0.23）を過ぎて昼にする
            float currentTime = dayNightCycle.currentTimeOfDay;
            if (currentTime >= 0.75f || currentTime <= 0.23f)
            {
                // 夜の時間なら、次の昼の時間に設定
                dayNightCycle.currentTimeOfDay = 0.5f; // 正午
                Debug.Log("睡眠により時間が進み、昼になりました");
            }
        }
    }
    
    // CampFireの有効化をチェック
    void CheckCampFireActivation()
    {
        // 近くのCampFireを探す
        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, campFireActivationDistance);
        
        foreach (Collider col in nearbyColliders)
        {
            if (col.CompareTag("CampFire"))
            {
                CampFireController campFire = col.GetComponent<CampFireController>();
                if (campFire != null && !campFire.IsActive())
                {
                    Debug.Log("CampFire found, activating with TreeFire");
                    ActivateCampFire(campFire);
                    break;
                }
            }
        }
    }
    
    // CampFireを有効化
    void ActivateCampFire(CampFireController campFire)
    {
        if (campFire == null) return;
        
        Debug.Log("Activating CampFire");
        
        // CampFireを有効化
        campFire.Activate();
        
        // TreeFireを消費（装備から削除）
        UnequipTreeFire();
        
        // プレイヤーに通知
        Debug.Log("CampFire activated! TreeFire consumed.");
    }
    
    // ナイフを使用してwolfをmeatに変える
    void TryUseKnifeOnWolf()
    {
        Debug.Log("Attempting to use knife on wolf");
        
        // 近くの倒れたwolfを探す
        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, knifeUseDistance);
        
        foreach (Collider col in nearbyColliders)
        {
            if (col.CompareTag("Wolf"))
            {
                DeerController wolf = col.GetComponent<DeerController>();
                if (wolf != null && wolf.CanBeCarried() && !wolf.IsBeingProcessed())
                {
                    Debug.Log("Found dead wolf, processing with knife");
                    ProcessWolfToMeat(wolf);
                    break;
                }
            }
        }
    }
    
    // wolfをmeatに変える処理
    void ProcessWolfToMeat(DeerController wolf)
    {
        if (wolf == null) return;
        
        Debug.Log("Processing wolf to meat");
        
        // wolfの位置を取得
        Vector3 wolfPosition = wolf.transform.position;
        Quaternion wolfRotation = wolf.transform.rotation;
        
        // wolfを破壊
        Destroy(wolf.gameObject);
        
        // meatを生成（meatのプレハブが必要）
        GameObject meatPrefab = GetMeatPrefab();
        if (meatPrefab != null)
        {
            GameObject meat = Instantiate(meatPrefab, wolfPosition, wolfRotation);
            Debug.Log("Meat created from wolf");
            
            // meatを拾えるようにする
            // SetupMeatForPickup(meat);
        }
        else
        {
            Debug.LogWarning("Meats container not found!");
        }
        
        // ナイフの装備を解除
        // UnequipKnife();
        Debug.Log("Knife unequipped after processing wolf");
    }
    
    // meatのプレハブを取得
    GameObject GetMeatPrefab()
    {
        if (meatsPrefab == null)
        {
            Debug.LogError("Meats prefab not assigned in Inspector!");
            return null;
        }
        return meatsPrefab;
        // Meatsプレハブの子オブジェクトからランダムにmeatプレハブを選択
        // int childCount = meatsPrefab.transform.childCount;
        // if (childCount == 0)
        // {
        //     Debug.LogWarning("No meat prefabs found in Meats prefab!");
        //     return null;
        // }
        
        // // ランダムにmeatプレハブを選択
        // int randomIndex = Random.Range(0, childCount);
        // GameObject selectedMeat = meatsPrefab.transform.GetChild(randomIndex).gameObject;
        
        // Debug.Log($"Selected meat prefab: {selectedMeat.name} from index {randomIndex}");
        // return selectedMeat;
    }
    
    
    
    // ナイフを装備
    public void EquipKnife()
    {
        if (hasKnife) return; // 既に装備済み
        
        hasKnife = true;
        Debug.Log("Knife equipped");
        
        // ナイフを右手に装備
        if (rightHandTransform != null && knifePrefab != null)
        {
            // ナイフをインスタンス化して右手の子にする
            equippedKnife = Instantiate(knifePrefab, rightHandTransform.position, rightHandTransform.rotation);
            equippedKnife.transform.SetParent(rightHandTransform);
            
            // 位置と回転を調整
            equippedKnife.transform.localPosition = new Vector3(0f, -0.07f, 0f); // Y軸で-0.5単位下に
            equippedKnife.transform.localRotation = Quaternion.identity;
            
            // 必要に応じて回転を調整（ナイフの向きを調整）
            equippedKnife.transform.Rotate(0, 0, 45f); // 例：Z軸で45度回転
            
            // ナイフの物理演算を停止
            Rigidbody knifeRb = equippedKnife.GetComponent<Rigidbody>();
            if (knifeRb != null)
            {
                knifeRb.isKinematic = true;
                knifeRb.useGravity = false;
            }
            
            // ナイフのColliderを無効化
            Collider knifeCollider = equippedKnife.GetComponent<Collider>();
            if (knifeCollider != null)
            {
                knifeCollider.enabled = false;
            }
            
            Debug.Log("Knife equipped to right hand");
        }
        else
        {
            if (rightHandTransform == null)
                Debug.LogError("RightHandTransform is not assigned!");
            if (knifePrefab == null)
                Debug.LogError("KnifePrefab is not assigned!");
        }
    }
    
    // ナイフを外す
    public void UnequipKnife()
    {
        if (!hasKnife) return; // 装備されていない
        
        hasKnife = false;
        Debug.Log("Knife unequipped");
        
        // 装備中のナイフを破壊
        if (equippedKnife != null)
        {
            Destroy(equippedKnife);
            equippedKnife = null;
            Debug.Log("Equipped knife destroyed");
        }
    }
    
    // Axeを装備
    public void EquipAxe()
    {
        if (hasAxe) return; // 既に装備済み
        
        hasAxe = true;
        Debug.Log("Axe equipped");
        
        // Axeを左手に装備
        if (leftHandTransform != null && axePrefab != null)
        {
            Debug.Log($"EquipAxe: leftHandTransform位置: {leftHandTransform.position}, 回転: {leftHandTransform.rotation}");
            Debug.Log($"EquipAxe: axePrefab: {axePrefab.name}");
            
            // Axeをインスタンス化して左手の子にする
            equippedAxe = Instantiate(axePrefab, leftHandTransform.position, leftHandTransform.rotation);
            Debug.Log($"EquipAxe: Axeを生成しました: {equippedAxe.name}");
            Debug.Log($"EquipAxe: 生成されたAxeの位置: {equippedAxe.transform.position}");
            
            equippedAxe.transform.SetParent(leftHandTransform);
            Debug.Log($"EquipAxe: Axeを左手の子オブジェクトに設定しました");
            
            // 位置と回転を調整
            equippedAxe.transform.localPosition = new Vector3(-0.02f, 0.03f, -0.25f); // 2枚目の位置に変更
            equippedAxe.transform.localRotation = Quaternion.identity;
            Debug.Log($"EquipAxe: AxeのlocalPositionを設定: {equippedAxe.transform.localPosition}");
            
            // 必要に応じて回転を調整（Axeの向きを調整）
            equippedAxe.transform.Rotate(85f, 95.1f, 115f); // 2枚目の回転値に変更
            Debug.Log($"EquipAxe: Axeの回転を調整: {equippedAxe.transform.rotation}");
            
            // Axeの物理演算を停止
            Rigidbody axeRb = equippedAxe.GetComponent<Rigidbody>();
            if (axeRb != null)
            {
                axeRb.isKinematic = true;
                axeRb.useGravity = false;
                Debug.Log($"EquipAxe: AxeのRigidbodyを設定: isKinematic={axeRb.isKinematic}, useGravity={axeRb.useGravity}");
            }
            else
            {
                Debug.LogWarning("EquipAxe: AxeにRigidbodyコンポーネントが見つかりません");
            }
            
            // AxeのColliderを無効化
            Collider axeCollider = equippedAxe.GetComponent<Collider>();
            if (axeCollider != null)
            {
                axeCollider.enabled = false;
                Debug.Log($"EquipAxe: AxeのColliderを無効化: {axeCollider.enabled}");
            }
            else
            {
                Debug.LogWarning("EquipAxe: AxeにColliderコンポーネントが見つかりません");
            }
            
            Debug.Log($"EquipAxe: Axeの装備が完了しました。hasAxe={hasAxe}, equippedAxe={equippedAxe.name}");
        }
        else
        {
            if (leftHandTransform == null)
                Debug.LogError("EquipAxe: LeftHandTransform is not assigned!");
            if (axePrefab == null)
                Debug.LogError("EquipAxe: AxePrefab is not assigned!");
        }
    }
    
    // Axeを外す
    public void UnequipAxe()
    {
        if (!hasAxe) return; // 装備されていない
        
        hasAxe = false;
        Debug.Log("Axe unequipped");
        
        // 装備中のAxeを破壊
        if (equippedAxe != null)
        {
            Destroy(equippedAxe);
            equippedAxe = null;
            Debug.Log("Equipped axe destroyed");
        }
    }
    
    // Shovelを装備
    public void EquipShovel(GameObject shovelPrefab)
    {
        if (hasShovel) return; // 既に装備済み
        
        hasShovel = true;
        Debug.Log("Shovel equipped");
        
        // Shovelを右手に装備
        if (rightHandTransform != null && shovelPrefab != null)
        {
            // Shovelをインスタンス化して右手の子にする
            equippedShovel = Instantiate(shovelPrefab, rightHandTransform.position, rightHandTransform.rotation);
            equippedShovel.transform.SetParent(rightHandTransform);
            
            // 位置と回転を調整
            equippedShovel.transform.localPosition = new Vector3(-0.08f, -0.36f, 0.72f); // 指定された位置
            equippedShovel.transform.localRotation = Quaternion.identity;
            
            // シャベルの向きを調整（指定された回転値）
            equippedShovel.transform.Rotate(67.8f, 190.5f, 7.93f); // X: 67.8, Y: 190.5, Z: 7.93
            // 他の向きにしたい場合は以下の値を調整してください：
            // X軸: 前後に傾ける（例：-45fで前に傾く）
            // Y軸: 左右に回転（例：90fで90度回転）
            // Z軸: ねじる（例：180fで180度回転）
            
            // Shovelの物理演算を停止
            Rigidbody shovelRb = equippedShovel.GetComponent<Rigidbody>();
            if (shovelRb != null)
            {
                shovelRb.isKinematic = true;
                shovelRb.useGravity = false;
            }
            
            // ShovelのColliderを無効化
            Collider shovelCollider = equippedShovel.GetComponent<Collider>();
            if (shovelCollider != null)
            {
                shovelCollider.enabled = false;
            }
            
            Debug.Log("Shovel equipped to right hand");
        }
        else
        {
            if (rightHandTransform == null)
                Debug.LogError("RightHandTransform is not assigned!");
            if (shovelPrefab == null)
                Debug.LogError("ShovelPrefab is not assigned!");
        }
    }
    
    // Shovelを外す
    public void UnequipShovel()
    {
        if (!hasShovel) return; // 装備されていない
        
        hasShovel = false;
        Debug.Log("Shovel unequipped");
        
        // 装備中のShovelを破壊
        if (equippedShovel != null)
        {
            Destroy(equippedShovel);
            equippedShovel = null;
            Debug.Log("Equipped shovel destroyed");
        }
    }
    
    // Shovelを持っているかチェック
    public bool HasShovel()
    {
        return hasShovel;
    }
    
    // 装備中のShovelを取得
    public GameObject GetEquippedShovel()
    {
        return equippedShovel;
    }
    
    // 斧を使って木を切る
    void TryUseAxeOnTree()
    {
        Debug.Log("=== TryUseAxeOnTree: 斧で木を切ろうとしています ===");
        Debug.Log($"TryUseAxeOnTree: プレイヤーの位置: {transform.position}");
        Debug.Log($"TryUseAxeOnTree: 斧使用可能距離: {axeUseDistance}");
        
        // 近くのColliderを探す
        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, axeUseDistance);
        Debug.Log($"TryUseAxeOnTree: 近くのCollider数: {nearbyColliders.Length}");
        
        // すべてのColliderの詳細情報を出力
        for (int i = 0; i < nearbyColliders.Length; i++)
        {
            Collider col = nearbyColliders[i];
            float distance = Vector3.Distance(transform.position, col.transform.position);
            Debug.Log($"TryUseAxeOnTree: Collider[{i}]: {col.name}");
            Debug.Log($"  - Tag: {col.tag}");
            Debug.Log($"  - 距離: {distance:F2}");
            Debug.Log($"  - 位置: {col.transform.position}");
            Debug.Log($"  - Collider有効: {col.enabled}");
            Debug.Log($"  - IsTrigger: {col.isTrigger}");
            Debug.Log($"  - Colliderサイズ: {col.bounds.size}");
            Debug.Log($"  - Collider中心: {col.bounds.center}");
            
            // 木の場合の追加情報
            if (col.CompareTag("Tree"))
            {
                Debug.Log($"  - ★木として認識されました！");
                TreeController tree = col.GetComponent<TreeController>();
                if (tree != null)
                {
                    Debug.Log($"  - TreeControllerコンポーネント: あり");
                    Debug.Log($"  - IsBeingChopped: {tree.IsBeingChopped()}");
                }
                else
                {
                    Debug.Log($"  - TreeControllerコンポーネント: なし");
                }
            }
            else
            {
                Debug.Log($"  - 木ではありません（Tag: {col.tag}）");
            }
            Debug.Log("  ---");
        }
        
        bool treeFound = false;
        foreach (Collider col in nearbyColliders)
        {
            if (col.CompareTag("Tree"))
            {
                Debug.Log($"TryUseAxeOnTree: 木を発見: {col.name}");
                treeFound = true;
                
                TreeController tree = col.GetComponent<TreeController>();
                if (tree != null)
                {
                    Debug.Log($"TryUseAxeOnTree: TreeControllerコンポーネントを発見: {tree.name}");
                    
                    if (!tree.IsBeingChopped())
                    {
                        Debug.Log($"TryUseAxeOnTree: 木を切る処理を開始します");
                        ChopTree(tree);
                        break;
                    }
                    else
                    {
                        Debug.Log($"TryUseAxeOnTree: この木は既に切られているか、他のプレイヤーが切っています");
                    }
                }
                else
                {
                    Debug.LogWarning($"TryUseAxeOnTree: {col.name}にTreeControllerコンポーネントがありません");
                }
            }
        }
        
        if (!treeFound)
        {
            Debug.LogWarning("TryUseAxeOnTree: 近くに木が見つかりませんでした");
            Debug.LogWarning("TryUseAxeOnTree: 木のColliderが見つからない理由を調査中...");
            
            // 木のオブジェクトを直接探してみる
            GameObject[] allObjects = FindObjectsOfType<GameObject>();
            int treeCount = 0;
            foreach (GameObject obj in allObjects)
            {
                if (obj.CompareTag("Tree"))
                {
                    treeCount++;
                    Collider objCollider = obj.GetComponent<Collider>();
                    if (objCollider != null)
                    {
                        float distance = Vector3.Distance(transform.position, obj.transform.position);
                        Debug.LogWarning($"TryUseAxeOnTree: 木を発見: {obj.name}, 距離: {distance:F2}, Collider有効: {objCollider.enabled}, Colliderサイズ: {objCollider.bounds.size}");
                    }
                    else
                    {
                        Debug.LogWarning($"TryUseAxeOnTree: 木を発見: {obj.name}, しかしColliderがありません");
                    }
                }
            }
            Debug.LogWarning($"TryUseAxeOnTree: シーン内の木の総数: {treeCount}");
        }
        
        Debug.Log("=== TryUseAxeOnTree: 処理完了 ===");
    }
    
    // 木を切る処理
    void ChopTree(TreeController tree)
    {
        if (tree == null) return;
        
        Debug.Log("=== ChopTree: 木を切る処理を開始 ===");
        Debug.Log($"ChopTree: 対象の木: {tree.name}");
        Debug.Log($"ChopTree: 木の位置: {tree.transform.position}");
        
        // 木の位置を取得
        Vector3 treePosition = tree.transform.position;
        Quaternion treeRotation = tree.transform.rotation;
        
        // 木を切る（3回目で完了）
        bool treeChopped = tree.Chop();
        
        if (treeChopped)
        {
            // 木が完全に切られた
            Debug.Log("ChopTree: 木が完全に切られました！");
            
            // 木を破壊
            Destroy(tree.gameObject);
            Debug.Log($"ChopTree: 木を破壊しました: {tree.name}");
            
            // Woodを生成（木から少し離れた位置）
            Vector3 woodPosition = GetWoodSpawnPosition(treePosition);
            Quaternion woodRotation = Quaternion.Euler(-90f, 0f, 0f); // X軸-90度回転
            GameObject wood = Instantiate(woodPrefab, woodPosition, woodRotation);
            Debug.Log($"ChopTree: Woodを生成しました: {wood.name}");
            Debug.Log($"ChopTree: Woodの生成位置: {woodPosition}");
            Debug.Log($"ChopTree: Woodの回転: {woodRotation.eulerAngles}");
            
            // Woodを拾えるようにする
            // SetupWoodForPickup(wood);
            
            // 斧の耐久度を減少（オプション）
            // DecreaseAxeDurability();
        }
        else
        {
            // まだ切られていない
            int currentProgress = tree.GetChopProgress();
            Debug.Log($"ChopTree: 木を1回切りました！進捗: {currentProgress}/3");
            
            if (currentProgress == 1)
            {
                Debug.Log("ChopTree: 1回目の切り込み完了");
            }
            else if (currentProgress == 2)
            {
                Debug.Log("ChopTree: 2回目の切り込み完了 - あと1回で切れます！");
            }
        }
        
        Debug.Log("=== ChopTree: 処理完了 ===");
    }
    
    // Woodの生成位置を取得（プレイヤーの目の前）
    Vector3 GetWoodSpawnPosition(Vector3 treePosition)
    {
        // プレイヤーの前方にWoodを生成
        Vector3 playerForward = transform.forward;
        Vector3 spawnPosition = transform.position + playerForward * 3f; // プレイヤーの前方3f
        
        // Y座標をプレイヤーの足ぐらいの高さに調整
        spawnPosition.y = transform.position.y - 0.5f; // プレイヤーの足ぐらいの高さ
        
        Debug.Log($"GetWoodSpawnPosition: 木の位置: {treePosition}");
        Debug.Log($"GetWoodSpawnPosition: プレイヤーの位置: {transform.position}");
        Debug.Log($"GetWoodSpawnPosition: プレイヤーの向き: {playerForward}");
        Debug.Log($"GetWoodSpawnPosition: Wood生成位置: {spawnPosition}");
        
        return spawnPosition;
    }
    
   
    
    // 既存のメソッド...
    void TryPickUpWolf()
    {
        // 近くの狼を探す
        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, carryDistance);
        
        foreach (Collider col in nearbyColliders)
        {
            if (col.CompareTag("Wolf"))
            {
                DeerController wolf = col.GetComponent<DeerController>();
                if (wolf != null && wolf.CanBeCarried())
                {
                    StartCarrying(wolf);
                    break;
                }
            }
        }
    }
    
    void StartCarrying(DeerController wolf)
    {
        if (carryPoint == null)
        {
            Debug.LogError("CarryPoint is not assigned!");
            return;
        }
        
        carriedWolf = wolf;
        isCarrying = true;
        
        // 狼の持ち運び開始
        wolf.BeginCarrying(carryPoint);
        
        Debug.Log("Started carrying wolf!");
    }
    
    void DropWolf()
    {
        if (carriedWolf != null)
        {
            carriedWolf.StopCarrying();
            carriedWolf = null;
            isCarrying = false;
            
            Debug.Log("Dropped wolf!");
        }
    }
    
    // 持ち運び中かチェック
    public bool IsCarrying()
    {
        return isCarrying;
    }
    
    // 持ち運んでいる狼を取得
    public DeerController GetCarriedWolf()
    {
        return carriedWolf;
    }
    
    // ナイフを持っているかチェック
    public bool HasKnife()
    {
        return hasKnife;
    }
    
    // 装備中のナイフを取得
    public GameObject GetEquippedKnife()
    {
        return equippedKnife;
    }
    
    // Axeを持っているかチェック
    public bool HasAxe()
    {
        return hasAxe;
    }
    
    // 装備中のAxeを取得
    public GameObject GetEquippedAxe()
    {
        return equippedAxe;
    }
    
    // TreeFireを装備
    public void EquipTreeFire()
    {
        if (hasTreeFire) return; // 既に装備済み
        
        hasTreeFire = true;
        Debug.Log("TreeFire equipped");
        
        // TreeFireを右手に装備
        if (rightHandTransform != null && treeFirePrefab != null)
        {
            // TreeFireをインスタンス化して右手の子にする
            equippedTreeFire = Instantiate(treeFirePrefab, rightHandTransform.position, rightHandTransform.rotation);
            equippedTreeFire.transform.SetParent(rightHandTransform);
            
            // 位置と回転を調整
            equippedTreeFire.transform.localPosition = new Vector3(0f, .35f, -.4f); // Y軸で少し下に
            equippedTreeFire.transform.localRotation = Quaternion.identity;
            
            // 必要に応じて回転を調整（TreeFireの向きを調整）
            equippedTreeFire.transform.Rotate(0f, 180f,0f); // 必要に応じて調整
            
            // TreeFireの物理演算を停止
            Rigidbody treeFireRb = equippedTreeFire.GetComponent<Rigidbody>();
            if (treeFireRb != null)
            {
                treeFireRb.isKinematic = true;
                treeFireRb.useGravity = false;
            }
            
            // TreeFireのColliderを無効化
            Collider treeFireCollider = equippedTreeFire.GetComponent<Collider>();
            if (treeFireCollider != null)
            {
                treeFireCollider.enabled = false;
            }
            
            Debug.Log("TreeFire equipped to right hand");
        }
        else
        {
            if (rightHandTransform == null)
                Debug.LogError("RightHandTransform is not assigned!");
            if (treeFirePrefab == null)
                Debug.LogError("TreeFirePrefab is not assigned!");
        }
    }
    
    // TreeFireを外す
    public void UnequipTreeFire()
    {
        if (!hasTreeFire) return; // 装備されていない
        
        hasTreeFire = false;
        Debug.Log("TreeFire unequipped");
        
        // 装備中のTreeFireを破壊
        if (equippedTreeFire != null)
        {
            Destroy(equippedTreeFire);
            equippedTreeFire = null;
            Debug.Log("Equipped TreeFire destroyed");
        }
    }
    
    // TreeFireを持っているかチェック
    public bool HasTreeFire()
    {
        return hasTreeFire;
    }
    
    // 装備中のTreeFireを取得
    public GameObject GetEquippedTreeFire()
    {
        return equippedTreeFire;
    }
    
    // PrepareMeatを装備
    public void EquipPrepareMeat(GameObject prepareMeatPrefab)
    {
        if (hasPrepareMeat) return; // 既に装備済み
        
        hasPrepareMeat = true;
        Debug.Log("PrepareMeat equipped");
        
        if (rightHandTransform != null && prepareMeatPrefab != null)
        {
            // PrepareMeatをインスタンス化して右手の子にする
            equippedPrepareMeat = Instantiate(prepareMeatPrefab, rightHandTransform.position, rightHandTransform.rotation);
            equippedPrepareMeat.transform.SetParent(rightHandTransform);
            
            
            equippedPrepareMeat.transform.localPosition = new Vector3(0f, -0.1f, -0.6f);
            equippedPrepareMeat.transform.localRotation = Quaternion.identity;
            equippedPrepareMeat.transform.Rotate(-90f, 0f, 0f); 
            
            // 物理演算を停止
            Rigidbody meatRb = equippedPrepareMeat.GetComponent<Rigidbody>();
            if (meatRb != null)
            {
                meatRb.isKinematic = true;
                meatRb.useGravity = false;
            }
            
            // Colliderを無効化
            Collider meatCollider = equippedPrepareMeat.GetComponent<Collider>();
            if (meatCollider != null)
            {
                meatCollider.enabled = false;
            }
            
            Debug.Log("PrepareMeat equipped to right hand");
        }
        else
        {
            if (rightHandTransform == null)
                Debug.LogError("RightHandTransform is not assigned!");
            if (prepareMeatPrefab == null)
                Debug.LogError("PrepareMeatPrefab is not assigned!");
        }
    }
    
    // PrepareMeatを外す
    public void UnequipPrepareMeat()
    {
        if (!hasPrepareMeat) return; // 装備されていない
        
        hasPrepareMeat = false;
        Debug.Log("PrepareMeat unequipped");
        
        // 装備中のPrepareMeatを破壊
        if (equippedPrepareMeat != null)
        {
            Destroy(equippedPrepareMeat);
            equippedPrepareMeat = null;
            Debug.Log("Equipped PrepareMeat destroyed");
        }
    }
    
    // PrepareMeatを持っているかチェック
    public bool HasPrepareMeat()
    {
        return hasPrepareMeat;
    }
    
    // 装備中のPrepareMeatを取得
    public GameObject GetEquippedPrepareMeat()
    {
        return equippedPrepareMeat;
    }
    
    // 装備中のアイテムを全て解除（既存のメソッドを修正）
    public void UnequipAllItems()
    {
        // Spearを解除
        RightArms rightArms = FindObjectOfType<RightArms>();
        if (rightArms != null && rightArms.HasSpear())
        {
            rightArms.DropSpear();
            Debug.Log("Spear unequipped");
        }
        
        // Knifeを解除
        if (hasKnife)
        {
            UnequipKnife();
            Debug.Log("Knife unequipped");
        }
        
        // Axeを解除
        if (hasAxe)
        {
            UnequipAxe();
            Debug.Log("Axe unequipped");
        }
        
        // Shovelを解除
        if (hasShovel)
        {
            UnequipShovel();
            Debug.Log("Shovel unequipped");
        }
        
        // TreeFireを解除
        if (hasTreeFire)
        {
            UnequipTreeFire();
            Debug.Log("TreeFire unequipped");
        }
        
        if (hasPrepareMeat) // ← 追加
        {
            UnequipPrepareMeat();
            Debug.Log("PrepareMeat unequipped");
        }
    }

    // 木との衝突検出（Trigger）
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"=== OnTriggerEnter: プレイヤーが何かと衝突しました ===");
        Debug.Log($"OnTriggerEnter: 衝突したオブジェクト: {other.name}");
        Debug.Log($"OnTriggerEnter: 衝突したオブジェクトのTag: {other.tag}");
        Debug.Log($"OnTriggerEnter: 衝突したオブジェクトの位置: {other.transform.position}");
        Debug.Log($"OnTriggerEnter: プレイヤーの位置: {transform.position}");
        Debug.Log($"OnTriggerEnter: 距離: {Vector3.Distance(transform.position, other.transform.position):F2}");
        
        if (other.CompareTag("Tree"))
        {
            Debug.Log($"OnTriggerEnter: 木との衝突を検出！木の名前: {other.name}");
            
            // 木のColliderの詳細情報
            Collider treeCollider = other.GetComponent<Collider>();
            if (treeCollider != null)
            {
                Debug.Log($"OnTriggerEnter: 木のCollider情報:");
                Debug.Log($"  - 有効: {treeCollider.enabled}");
                Debug.Log($"  - IsTrigger: {treeCollider.isTrigger}");
                Debug.Log($"  - サイズ: {treeCollider.bounds.size}");
                Debug.Log($"  - 中心: {treeCollider.bounds.center}");
            }
            else
            {
                Debug.LogWarning("OnTriggerEnter: 木にColliderコンポーネントがありません");
            }
        }
        else
        {
            Debug.Log($"OnTriggerEnter: 木以外のオブジェクトとの衝突: {other.name} (Tag: {other.tag})");
        }
        
        Debug.Log("=== OnTriggerEnter: 処理完了 ===");
    }
    
    // 木との衝突検出（Collision）
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"=== OnCollisionEnter: プレイヤーが何かと物理衝突しました ===");
        Debug.Log($"OnCollisionEnter: 衝突したオブジェクト: {collision.gameObject.name}");
        Debug.Log($"OnCollisionEnter: 衝突したオブジェクトのTag: {collision.gameObject.tag}");
        Debug.Log($"OnCollisionEnter: 衝突したオブジェクトの位置: {collision.gameObject.transform.position}");
        Debug.Log($"OnCollisionEnter: プレイヤーの位置: {transform.position}");
        Debug.Log($"OnCollisionEnter: 距離: {Vector3.Distance(transform.position, collision.gameObject.transform.position):F2}");
        
        if (collision.gameObject.CompareTag("Tree"))
        {
            Debug.Log($"OnCollisionEnter: 木との物理衝突を検出！木の名前: {collision.gameObject.name}");
            
            // 木のColliderの詳細情報
            Collider treeCollider = collision.gameObject.GetComponent<Collider>();
            if (treeCollider != null)
            {
                Debug.Log($"OnCollisionEnter: 木のCollider情報:");
                Debug.Log($"  - 有効: {treeCollider.enabled}");
                Debug.Log($"  - IsTrigger: {treeCollider.isTrigger}");
                Debug.Log($"  - サイズ: {treeCollider.bounds.size}");
                Debug.Log($"  - 中心: {treeCollider.bounds.center}");
            }
            else
            {
                Debug.LogWarning("OnCollisionEnter: 木にColliderコンポーネントがありません");
            }
        }
        else
        {
            Debug.Log($"OnCollisionEnter: 木以外のオブジェクトとの物理衝突: {collision.gameObject.name} (Tag: {collision.gameObject.tag})");
        }
        
        Debug.Log("=== OnCollisionEnter: 処理完了 ===");
    }
    
    // 木との衝突終了（Trigger）
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Tree"))
        {
            Debug.Log($"=== OnTriggerExit: 木との衝突が終了しました ===");
            Debug.Log($"OnTriggerExit: 木の名前: {other.name}");
            Debug.Log($"OnTriggerExit: プレイヤーの位置: {transform.position}");
            Debug.Log($"OnTriggerExit: 木の位置: {other.transform.position}");
            Debug.Log($"OnTriggerExit: 距離: {Vector3.Distance(transform.position, other.transform.position):F2}");
            Debug.Log("=== OnTriggerExit: 処理完了 ===");
        }
    }
    
    // 木との衝突終了（Collision）
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Tree"))
        {
            Debug.Log($"=== OnCollisionExit: 木との物理衝突が終了しました ===");
            Debug.Log($"OnCollisionExit: 木の名前: {collision.gameObject.name}");
            Debug.Log($"OnCollisionExit: プレイヤーの位置: {transform.position}");
            Debug.Log($"OnCollisionExit: 木の位置: {collision.gameObject.transform.position}");
            Debug.Log($"OnCollisionExit: 距離: {Vector3.Distance(transform.position, collision.gameObject.transform.position):F2}");
            Debug.Log("=== OnCollisionExit: 処理完了 ===");
        }
    }
}


