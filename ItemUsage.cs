using UnityEngine;

public class ItemUsage : MonoBehaviour
{
    public GameObject useButton;
    private Items selectedItem;

    // アイテムボタンが押されたときに呼ぶ
    public void OnItemSelected(Items item)
    {
        selectedItem = item;
        useButton.SetActive(true);  // 「使う」ボタン表示
    }

    public void OnUseButtonPressed()
    {
        if (selectedItem != null)
        {
            UseItem(selectedItem);
            useButton.SetActive(false);
            // UIの再描画なども行う
        }
    }

    private void UseItem(Items item)
    {
        Debug.Log("UseItem: ");
    }

}
