using UnityEngine;

public class TreeController : MonoBehaviour
{
    [Header("Tree Settings")]
    [SerializeField] int maxChopCount = 3; // 木を切るのに必要な回数
    [SerializeField] GameObject treeStumpPrefab; // 切り株のプレハブ（オプション）
    
    private int currentChopCount = 0; // 現在の切られた回数
    private bool isBeingChopped = false; // 切られている最中か
    private bool isCompletelyChopped = false; // 完全に切られたか
    
    void Start()
    {
        // 初期設定
        currentChopCount = 0;
        isBeingChopped = false;
        isCompletelyChopped = false;
    }
    
    // 木を切る
    public bool Chop()
    {
        if (isCompletelyChopped) return true; // 既に完全に切られている
        
        isBeingChopped = true;
        currentChopCount++;
        
        Debug.Log($"Tree chopped! Progress: {currentChopCount}/{maxChopCount}");
        
        // 切る音やエフェクトを再生（オプション）
        PlayChopEffect();
        
        // 3回切られたかチェック
        if (currentChopCount >= maxChopCount)
        {
            isCompletelyChopped = true;
            isBeingChopped = false;
            Debug.Log("Tree completely chopped!");
            return true; // 完全に切られた
        }
        
        isBeingChopped = false;
        return false; // まだ切られていない
    }
    
    // 切るエフェクトを再生（オプション）
    void PlayChopEffect()
    {
        // 音を再生
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.Play();
        }
        
        // パーティクルエフェクトを再生（オプション）
        // ParticleSystem chopEffect = GetComponent<ParticleSystem>();
        // if (chopEffect != null)
        // {
        //     chopEffect.Play();
        // }
    }
    
    // 切られている最中かチェック
    public bool IsBeingChopped()
    {
        return isBeingChopped;
    }
    
    // 完全に切られたかチェック
    public bool IsCompletelyChopped()
    {
        return isCompletelyChopped;
    }
    
    // 切る進捗を取得
    public int GetChopProgress()
    {
        return currentChopCount;
    }
    
    // 木の状態をリセット（デバッグ用）
    public void ResetTree()
    {
        currentChopCount = 0;
        isBeingChopped = false;
        isCompletelyChopped = false;
        Debug.Log("Tree reset");
    }
}
