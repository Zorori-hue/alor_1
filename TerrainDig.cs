using UnityEngine;

public class TerrainDig : MonoBehaviour
{
    public Terrain terrain;
    public float digDepth = 0.01f;
    
    [Header("掘削位置設定")]
    public bool useAbsolutePosition = true; // 絶対座標を使用するか
    public Vector3 absoluteDigPosition = new Vector3(1000f, 0f, 1000f); // 井戸の位置
    
    [Header("掘削範囲の詳細設定")]
    public bool useCustomDigArea = false; // カスタム掘削エリアを使用するか
    public Vector2 customDigSize = new Vector2(2f, 2f); // カスタム掘削サイズ（X, Z方向）
    public bool showDigPreview = true; // 掘削範囲のプレビューを表示するか
    
    [Header("掘削範囲の直接設定")]
    public int digWidth = 5;  // 掘削幅（ピクセル）
    public int digHeight = 5; // 掘削高さ（ピクセル）
    public bool useDirectSize = true; // 直接サイズを使用するか
    
    [Header("掘削高さ制限")]
    public float minDigHeight = 0.1f; // これ以下は掘れない高さ制限
    public bool enableHeightLimit = true; // 高さ制限を有効にするか
    
    [Header("掘削可能範囲設定")]
    public float digAllowedRadius = 100f; // 井戸から掘削可能な範囲（100m）
    
    [Header("シャベル制限")]
    public bool requireShovel = true; // シャベルが必要かどうか
    
    [Header("アニメーション設定")]
    public Animator playerAnimator; // プレイヤーのAnimator
    public string diggingAnimationName = "Digging"; // 掘削アニメーションの名前
    public float diggingAnimationDuration = 2f; // 掘削アニメーションの再生時間

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            // シャベルが必要で、シャベルを持っていない場合は掘削を中止
            if (requireShovel && !HasShovel())
            {
                Debug.LogWarning("シャベルを持っていません！掘削を中止します");
                return;
            }
            
            Vector3 playerPos = transform.position;

            // 掘削位置を決定（井戸の位置）
            Vector3 digPosition;
            if (useAbsolutePosition)
            {
                // 絶対座標を使用（井戸の位置）
                digPosition = absoluteDigPosition;
            }
            else
            {
                // プレイヤー相対座標を使用（従来の仕様）
                Vector3 playerForward = transform.forward;
                Vector3 playerRight = transform.right;
                digPosition = playerPos + (playerForward * 10f) + (playerRight * 0f);
            }

            // プレイヤーが井戸から掘削可能範囲内にいるかチェック
            float distanceToWell = Vector3.Distance(playerPos, digPosition);
            
            if (distanceToWell > digAllowedRadius)
            {
                Debug.LogWarning($"井戸から掘削可能範囲外です！距離: {distanceToWell:F2}m > 掘削可能範囲: {digAllowedRadius:F2}m");
                Debug.Log("掘削を中止します");
                return;
            }
            
            Debug.Log("井戸から掘削可能範囲内です！掘削を開始します");
            
            // 範囲内でシャベルを持っている場合は掘削アニメーションを再生
            if (requireShovel && HasShovel())
            {
                PlayDiggingAnimation();
            }

            // プレイヤーの位置を中心として掘削処理を開始
            Vector3 playerCenterPos = playerPos; // プレイヤーの位置を掘削中心とする

            // Terrainのローカル座標に変換（プレイヤー位置を中心とする）
            Vector3 terrainPos = playerCenterPos - terrain.transform.position;
            
            TerrainData terrainData = terrain.terrainData;

            int mapX = Mathf.FloorToInt((terrainPos.x / terrainData.size.x) * terrainData.heightmapResolution);
            int mapY = Mathf.FloorToInt((terrainPos.z / terrainData.size.z) * terrainData.heightmapResolution);

            // 掘削範囲を直接設定
            int width, height;
            if (useDirectSize)
            {
                // 直接サイズを使用
                width = digWidth;
                height = digHeight;
                Debug.Log($"直接設定された掘削範囲: {width}x{height}ピクセル");
            }
            else
            {
                // 従来の計算方法を使用
                int radius = Mathf.Clamp(Mathf.FloorToInt((5f / terrainData.size.x) * terrainData.heightmapResolution), 1, 10);
                width = radius * 2;
                height = radius * 2;
                Debug.Log($"計算された掘削範囲: {width}x{height}ピクセル");
            }
            
            Debug.Log($"掘削範囲: {width}x{height}ピクセル");

            // 座標範囲のチェック
            int startX = mapX - (width / 2);
            int startY = mapY - (height / 2);
            
            Debug.Log($"掘削範囲: X={startX}~{startX + width}, Y={startY}~{startY + height}");
            
            // 範囲が有効かチェック
            if (startX < 0 || startY < 0 || startX + width > terrainData.heightmapResolution || startY + height > terrainData.heightmapResolution)
            {
                startX = Mathf.Max(0, startX);
                startY = Mathf.Max(0, startY);
                width = Mathf.Min(width, terrainData.heightmapResolution - startX);
                height = Mathf.Min(height, terrainData.heightmapResolution - startY);
            }

            // 最小サイズを保証
            if (width <= 0 || height <= 0)
            {
                Debug.LogError("掘削範囲が無効です！処理を中止します");
                return;
            }

            // 掘削範囲が大きすぎないかチェック
            if (width > 300 || height > 300)
            {
                Debug.LogError("掘削範囲が大きすぎます！処理を中止します");
                return;
            }

            float[,] heights = terrainData.GetHeights(startX, startY, width, height);

            // 掘削前の高さを記録
            float maxHeightBefore = 0f;
            float minHeightBefore = float.MaxValue;
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    maxHeightBefore = Mathf.Max(maxHeightBefore, heights[x, y]);
                    minHeightBefore = Mathf.Min(minHeightBefore, heights[x, y]);
                }
            }
            
            // 現在の高さと高さ制限の比較
            Debug.Log($"=== 高さ制限チェック ===");
            Debug.Log($"現在の高さ: 最小={minHeightBefore:F2}m, 最大={maxHeightBefore:F2}m");
            Debug.Log($"高さ制限: {minDigHeight:F2}m");
            
            if (minHeightBefore < minDigHeight)
            {
                Debug.LogWarning($"⚠️ 最小高さ({minHeightBefore:F2}m) < 高さ制限({minDigHeight:F2}m) → 掘削不可");
            }
            else
            {
                Debug.Log($"✅ 最小高さ({minHeightBefore:F2}m) >= 高さ制限({minDigHeight:F2}m) → 掘削可能");
            }
            
            if (maxHeightBefore < minDigHeight)
            {
                Debug.LogWarning($"⚠️ 最大高さ({maxHeightBefore:F2}m) < 高さ制限({minDigHeight:F2}m) → 掘削不可");
            }
            else
            {
                Debug.Log($"✅ 最大高さ({maxHeightBefore:F2}m) >= 高さ制限({minDigHeight:F2}m) → 掘削可能");
            }
            Debug.Log($"================================");

            // 掘削処理（高さ制限付き）
            int dugCount = 0;
            int limitedCount = 0; // 高さ制限で掘削できなかった数
            float totalDugDepth = 0f; // 掘削された総深さ
            
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    float originalHeight = heights[x, y];
                    float targetHeight = heights[x, y] - digDepth;
                    
                    // 高さ制限をチェック（0.1m以下は掘れない）
                    if (enableHeightLimit && targetHeight <= minDigHeight)
                    {
                        limitedCount++;
                        continue; // このピクセルは掘削しない
                    }
                    
                    // 負の値にならないように制限
                    targetHeight = Mathf.Max(0, targetHeight);
                    
                    heights[x, y] = targetHeight;
                    
                    if (heights[x, y] < originalHeight)
                    {
                        dugCount++;
                        totalDugDepth += (originalHeight - heights[x, y]); // 掘削された深さを累積
                    }
                }
            }
            
            // 掘削結果の詳細ログ
            Debug.Log("=== 掘削結果サマリー ===");
            Debug.Log($"掘削範囲: {width}x{height}ピクセル");
            Debug.Log($"掘削されたピクセル数: {dugCount}/{width * height}");
            Debug.Log($"掘削されなかったピクセル数: {width * height - dugCount}");
            Debug.Log($"掘削成功率: {(float)dugCount / (width * height) * 100:F1}%");
            
            if (dugCount > 0)
            {
                Debug.Log($"平均掘削深さ: {totalDugDepth / dugCount:F4}m");
                Debug.Log($"総掘削深さ: {totalDugDepth:F4}m");
                Debug.Log($"最大掘削深さ: {digDepth:F4}m");
            }
            
            if (limitedCount > 0)
            {
                Debug.Log($"高さ制限により制限されたピクセル数: {limitedCount}");
                Debug.Log($"制限されたピクセルの割合: {(float)limitedCount / (width * height) * 100:F1}%");
            }
            
            // 掘削前の高さ比較（掘削処理の後）
            Debug.Log($"掘削前の高さ: 最小={minHeightBefore:F4}m, 最大={maxHeightBefore:F4}m");
            Debug.Log("================================");

            // 高さデータをTerrainに適用
            terrainData.SetHeights(startX, startY, heights);

            // 掘削後の高さを確認
            float maxHeightAfter = 0f;
            float minHeightAfter = float.MaxValue;
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    maxHeightAfter = Mathf.Max(maxHeightAfter, heights[x, y]);
                    minHeightAfter = Mathf.Min(minHeightAfter, heights[x, y]);
                }
            }
            
            // 掘削後の高さと変化量のログ
            Debug.Log($"掘削後の高さ: 最小={minHeightAfter:F4}m, 最大={maxHeightAfter:F4}m");
            Debug.Log($"掘削による高さ変化: 最小={minHeightBefore - minHeightAfter:F4}m, 最大={maxHeightBefore - maxHeightAfter:F4}m");
            Debug.Log("=== 地形掘削完了 ===");
        }
    }

    // 掘削範囲のプレビューを表示（Sceneビューで確認可能）
    void OnDrawGizmosSelected()
    {
        if (!showDigPreview || terrain == null) return;
        
        // 掘削位置を決定（井戸の位置）
        Vector3 digPosition;
        if (useAbsolutePosition)
        {
            digPosition = absoluteDigPosition;
        }
        else
        {
            Vector3 playerPos = transform.position;
            Vector3 playerForward = transform.forward;
            Vector3 playerRight = transform.right;
            digPosition = playerPos + (playerForward * 10f) + (playerRight * 0f);
        }
        
        // 井戸の位置にマーカー
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(digPosition, 1f);
        
        // 掘削可能範囲（井戸から100m）
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(digPosition, digAllowedRadius);
        
        // プレイヤーの位置
        Vector3 currentPlayerPos = transform.position;  // ← 変数名を変更
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(currentPlayerPos, 0.5f);
        
        // プレイヤーから井戸への線
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(currentPlayerPos, digPosition);
        
        // 掘削可能範囲内かチェック
        float distanceToWell = Vector3.Distance(currentPlayerPos, digPosition);
        if (distanceToWell <= digAllowedRadius)
        {
            // 掘削可能範囲内なら、プレイヤー中心の掘削範囲を表示
            Gizmos.color = Color.yellow;
            if (useCustomDigArea)
            {
                Vector3 size = new Vector3(customDigSize.x, 0.1f, customDigSize.y);
                Gizmos.DrawWireCube(currentPlayerPos, size);
            }
            else
            {
                // 直接設定されたサイズを使用
                float actualWidth = (digWidth * terrain.terrainData.size.x) / terrain.terrainData.heightmapResolution;
                float actualHeight = (digHeight * terrain.terrainData.size.z) / terrain.terrainData.heightmapResolution;
                Vector3 size = new Vector3(actualWidth, 0.1f, actualHeight);
                Gizmos.DrawWireCube(currentPlayerPos, size);
            }
        }
    }

    // プレイヤーがシャベルを持っているかチェック
    private bool HasShovel()
    {
        // PlayerCarryコンポーネントを探してシャベルの装備状態をチェック
        PlayerCarry playerCarry = FindObjectOfType<PlayerCarry>();
        if (playerCarry != null)
        {
            return playerCarry.HasShovel();
        }
        
        Debug.LogWarning("PlayerCarryコンポーネントが見つかりません");
        return false;
    }

    // 掘削アニメーションを再生
    private void PlayDiggingAnimation()
    {
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger(diggingAnimationName);
            Debug.Log($"掘削アニメーション '{diggingAnimationName}' を再生します。");
            
            // 指定時間後にアニメーションを停止
            StartCoroutine(StopDiggingAnimationAfterDuration());
        }
        else
        {
            Debug.LogWarning("プレイヤーのAnimatorが設定されていません。掘削アニメーションを再生できません。");
        }
    }
    
    // 指定時間後に掘削アニメーションを停止するコルーチン
    private System.Collections.IEnumerator StopDiggingAnimationAfterDuration()
    {
        yield return new WaitForSeconds(diggingAnimationDuration);
        
        if (playerAnimator != null)
        {
            playerAnimator.ResetTrigger(diggingAnimationName);
            Debug.Log("掘削アニメーションを停止しました。");
        }
    }
}


// 最大　  X　917　Y　232　Z　1076　　　　　

