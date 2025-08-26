using UnityEngine;

public class ItemPickUp : MonoBehaviour
{
    public Items itemData;
    
    private void OnTriggerEnter(Collider other)
    {
        
        if(other.CompareTag("Player"))
        {
            
            Debug.Log("OnTriggerEnter 起きましたよ");
            InventoryManager playerInv = other.GetComponent<InventoryManager>();
            if (playerInv != null) {
                Debug.Log("InventoryManager が見つかりました");
                    playerInv.Add(itemData);
                    Destroy(gameObject); // 拾ったらアイテムを消す
                }
        }
    }
}
