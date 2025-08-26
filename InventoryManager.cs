using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public RectTransform content;     // Scroll ViewのContent
    public GameObject itemPrefab;     // アイテムUIプレハブ
    

    public List<Items> items = new List<Items>();
    public InventoryUI inventoryUI;


    public void Add(Items item)
    {
        items.Add(item);
        
        // 食料アイテムの場合、進捗管理に通知
        if (IsFoodItem(item.itemName))
        {
            GameProgressTracker progressTracker = FindObjectOfType<GameProgressTracker>();
            if (progressTracker != null)
            {
                progressTracker.OnFoodCollected();
                Debug.Log($"食料アイテム {item.itemName} が追加されました。進捗を記録しました");
                
                // 進捗達成時のUI更新
                if (inventoryUI != null)
                {
                    inventoryUI.RefreshUI(items);
                }
            }
            else
            {
                Debug.LogWarning("GameProgressTrackerが見つかりません");
            }
        }
        else
        {
            // 通常のアイテム追加時はUIを更新
            if (inventoryUI != null)
            {
                inventoryUI.RefreshUI(items);
            }
        }
    }
    
    // 食料アイテムかどうかを判定
    bool IsFoodItem(string itemName)
    {
        return itemName == "Cheese" || itemName == "Almond" || itemName == "BlueBerry";
    }

    public void Remove(Items item){
        items.Remove(item);
        inventoryUI.RefreshUI(items);
    }


// public void AddItem(Items item){
//     GameObject itemGO = Instantiate(itemPrefab, content, false);

//         // プレハブ内のButtonを取得
//         Button button = itemGO.GetComponent<Button>();
//         Debug.Log("Button found");
//         if(button != null)
//         {
//             Debug.Log("Button clicked");
//             // クリック時にOnItemClicked呼ぶよう登録
//             button.onClick.AddListener(() => OnItemClicked(itemGO, item));
//         }

//         // 枠線や強調用UIはitemGOの子のオブジェクトとして用意しておく
//         SetSelectedVisual(itemGO, false);
// }
 

    
    
}
