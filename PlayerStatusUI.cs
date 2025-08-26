using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusUI : MonoBehaviour
{
    [SerializeField] private PlayerStatus playerStatus; // PlayerStatus参照
    [SerializeField] private Image hungerMeter;  // 空腹度ゲージImage

    void Update()
    {
        if (playerStatus != null)
        {
            // fillAmountは0〜1の範囲で割合を与える
            hungerMeter.fillAmount = (float)playerStatus.GetHungerRatio() / playerStatus.maxHunger;
        }
    }
    
}
