using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public RectTransform content;     // Scroll ViewのContent
    public GameObject itemPrefab;     // アイテムUIプレハブ
    

    public List<Items> items = new List<Items>();
    public InventoryUI inventoryUI;


    public void Add(Items item){
        Debug.Log("Add メソッドが呼ばれました");
        items.Add(item);
        inventoryUI.RefreshUI(items);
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
