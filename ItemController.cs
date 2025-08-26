using UnityEngine;

public class ItemController : MonoBehaviour
{
    public Items itemData;

private void OntriggerEnter(Collider other){
    Debug.Log("ItemController: OnTriggerEnter");
    if(other.CompareTag("Player")){
        Debug.Log("ItemController: Player detected");
     InventoryManager playerInv = other.GetComponent<InventoryManager>();
            if (playerInv != null) {
                Debug.Log("ItemController: InventoryManager found");
                playerInv.Add(itemData);
                Destroy(gameObject); // 拾ったらアイテムを消す
            }
    }
}
    
}
