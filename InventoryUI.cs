using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // TextMeshProUGUIを追加

public class InventoryUI : MonoBehaviour
{
    [Header("Item Prefabs")]
    public GameObject spearPrefab;  // 槍のPrefabを直接設定
    public GameObject cutTreePrefab; // cutTreeプレハブを追加
    
    [Header("UI References")]
    public Transform content;
    public GameObject itemPrefab;
    public GameObject useButton;      // 使うボタン
    public GameObject backBtn; // ← BackBtnの参照を追加
    public GameObject fireBtn; // FireBtnを追加
    
    [Header("数量設定UI")]
    public GameObject quantityPanel; // 数量設定パネル
    public GameObject minusButton; // マイナスボタン
    public GameObject plusButton; // プラスボタン
    public Text quantityText; // 数量表示テキスト
    public GameObject confirmButton; // 確認ボタン
    
    public Items selectedItem;
    private int selectedQuantity = 1; // 選択された数量
    private Dictionary<string, int> itemDisplayQuantities = new Dictionary<string, int>(); // アイテムの表示用数量を管理
    private Dictionary<string, bool> itemFirstUseFlags = new Dictionary<string, bool>(); // アイテムの初回使用フラグを管理

    public void RefreshUI(List<Items> items){
        foreach(Transform child in content){
            Destroy(child.gameObject);
        }
        
        // アイテムを個別に表示（グループ化せずに）
        foreach(var item in items){
            GameObject newItem = Instantiate(itemPrefab, content);
            Button button = newItem.GetComponent<Button>();
            if(button != null){
                button.onClick.AddListener(() => OnItemClicked(newItem, item, 1)); // 個別アイテムなので数量は1
            }
            SetSelectedVisual(newItem, false);
            
            // アイコンと名前を設定
            Image iconImage = newItem.transform.Find("ItemIcon").GetComponent<Image>();
            iconImage.sprite = item.icon;
            Text nameText = newItem.transform.Find("ItemName").GetComponent<Text>();
            nameText.text = item.itemName;
            
            // 表示用数量を初期化（ScriptableObjectのnumフィールドを基準）
            int displayQuantity = item.num > 0 ? item.num : 1;
            string itemKey = item.itemName;
            if (!itemDisplayQuantities.ContainsKey(itemKey))
            {
                itemDisplayQuantities[itemKey] = displayQuantity;
            }
            
            // 数量を表示（numTextを使用）
            Transform numTextTransform = newItem.transform.Find("numText");
            if (numTextTransform != null)
            {
                Debug.Log("numTextTransform が見つかりました");
                TextMeshProUGUI numText = numTextTransform.GetComponent<TextMeshProUGUI>();
                if (numText != null)
                {
                    int currentDisplayQuantity = itemDisplayQuantities[itemKey];
                    Debug.Log($"アイテム {item.itemName} の数量を設定: ×{currentDisplayQuantity}");
                    numText.text = $"×{currentDisplayQuantity}";
                    numText.gameObject.SetActive(true);
                }
                else
                {
                    Debug.LogWarning($"numTextにTextMeshProUGUIコンポーネントが設定されていません: {item.itemName}");
                }
            }
            else
            {
                Debug.LogWarning($"numTextが見つかりません: {item.itemName}");
            }
        }
        
        // 数量設定UIを初期化
        InitializeQuantityUI();
    }
    
    // 数量設定UIを初期化
    void InitializeQuantityUI()
    {
        if (quantityPanel != null)
        {
            quantityPanel.SetActive(false);
        }
        selectedQuantity = 1;
        UpdateQuantityText();
    }

           private void OnItemClicked(GameObject itemGO, Items item, int quantity)
    {
        Debug.Log($"アイテムが選択されました: {item.itemName} (数量: {quantity})");
        selectedItem = item;
        
        // 数量設定UIを表示
        ShowQuantityUI(quantity);
        
        // Woodアイテムの場合は両方のボタンを表示
        if (item.itemType == ItemType.Wood)
        {
            useButton.SetActive(true);
            fireBtn.SetActive(true);
            Debug.Log("Woodアイテムが選択されました - useボタンとFireBtnを表示");
        }
        else
        {
            // 他のアイテムの場合はuseボタンのみ表示
            useButton.SetActive(true);
            fireBtn.SetActive(false);
        }
        
        backBtn.SetActive(false); // 選択時はBackBtnを非表示
        
        // 選択状態の視覚的フィードバック
        foreach(Transform child in content) SetSelectedVisual(child.gameObject, false);
        SetSelectedVisual(itemGO, true);
    }
        private void SetSelectedVisual(GameObject itemGO, bool selected)
    {
        // 例：子オブジェクトの枠線Imageをオンオフ
        var frame = itemGO.transform.Find("SelectionFrame");
        if(frame != null)
            frame.gameObject.SetActive(selected);
    }

    public void OnUseButtonPressed()
    {
        Debug.Log("OnUseButtonPressed");
        
        if (selectedItem != null)
        {
            Debug.Log("Selected item: " + selectedItem.itemType);
            
            if (selectedItem.itemType == ItemType.Spear) 
            {
                Debug.Log("Attempting to pick up spear");
                
                RightArms player = FindObjectOfType<RightArms>();
                if (player != null) 
                {
                    Debug.Log("RightArms found, calling PickUpSpear");
                    
                    // spearPrefabが設定されているかチェック
                    if (selectedItem.spearPrefab != null)
                    {
                        player.PickUpSpear(selectedItem.spearPrefab);
                        
                        // 槍が正しく装備されたかチェック
                        if (player.HasSpear())
                        {
                            Debug.Log("Spear successfully equipped!");
                            
                            // 使用後は選択状態をクリア
                            useButton.SetActive(false);
                            backBtn.SetActive(true); // ← BackBtnを表示
                            selectedItem = null;
                            
                            // 枠線を全部消す
                            foreach(Transform child in content)
                                SetSelectedVisual(child.gameObject, false);
                        }
                        else
                        {
                            Debug.LogError("Failed to equip spear!");
                        }
                    }
                    else
                    {
                        Debug.LogError("Spear prefab is not assigned!");
                    }
                }
                else
                {
                    Debug.LogError("RightArms component not found!");
                }
            }
            else if (selectedItem.itemType == ItemType.BlueBerry)
            {
                // BlueBerryを使用してHP回復
                Debug.Log("Attempting to use BlueBerry for healing");
                PlayerStatus playerStatus = FindObjectOfType<PlayerStatus>();
                if (playerStatus != null)
                {
                    int healAmount = selectedItem.value;
                    playerStatus.IncreaseHunger(healAmount); // HP回復
                    Debug.Log($"BlueBerry used! HP recovered by {healAmount}");
                    
                    // アイテムの参照を保存
                    Items itemToRemove = selectedItem;
                    
                    // インベントリからアイテムを削除（先に実行）
                    RemoveItemFromInventory(itemToRemove);
                    
                    // アイテムを使用済みにする（後で実行）
                    useButton.SetActive(false);
                    backBtn.SetActive(true); // ← BackBtnを表示
                    selectedItem = null;
                    foreach(Transform child in content)
                        SetSelectedVisual(child.gameObject, false);
                }
                else
                {
                    Debug.LogError("PlayerStatus component not found!");
                }
            }
            else if (selectedItem.itemType == ItemType.knife)
            {
                // Knifeを装備
                Debug.Log("Attempting to equip knife");
                PlayerCarry playerCarry = FindObjectOfType<PlayerCarry>();
                if (playerCarry != null)
                {
                    playerCarry.EquipKnife();
                    Debug.Log("Knife equipped successfully!");
                    
                    // アイテムを使用済みにする
                    useButton.SetActive(false);
                    backBtn.SetActive(true); // ← BackBtnを表示
                    selectedItem = null;
                    foreach(Transform child in content)
                        SetSelectedVisual(child.gameObject, false);
                    
                    // インベントリからアイテムを削除
                    RemoveItemFromInventory(selectedItem);
                }
                else
                {
                    Debug.LogError("PlayerCarry component not found!");
                }
            }
            else if (selectedItem.itemType == ItemType.Axe)
            {
                // Axeを装備
                Debug.Log("Attempting to equip axe");
                PlayerCarry playerCarry = FindObjectOfType<PlayerCarry>();
                if (playerCarry != null)
                {
                    playerCarry.EquipAxe();
                    Debug.Log("Axe equipped successfully!");
                    
                    // アイテムを使用済みにする
                    useButton.SetActive(false);
                    backBtn.SetActive(true); // ← BackBtnを表示
                    selectedItem = null;
                    foreach(Transform child in content)
                        SetSelectedVisual(child.gameObject, false);
                    
                    // インベントリからアイテムを削除
                    RemoveItemFromInventory(selectedItem);
                }
                else
                {
                    Debug.LogError("PlayerCarry component not found!");
                }
            }
            // Woodの処理を削除
            else if (selectedItem.itemType == ItemType.Meat) // ← 追加：Meatの処理
            {
                // Meatを使用してPrepareMeatを装備
                Debug.Log("Attempting to use meat to create PrepareMeat");
                PlayerCarry playerCarry = FindObjectOfType<PlayerCarry>();
                if (playerCarry != null)
                {
                    Debug.Log("PrepareMeatPrefab: " + selectedItem.prepareMeatPrefab.name);
                    playerCarry.EquipPrepareMeat(selectedItem.prepareMeatPrefab);
                    Debug.Log("PrepareMeat equipped successfully!");
                    
                    // アイテムを使用済みにする
                    useButton.SetActive(false);
                    backBtn.SetActive(true); // ← BackBtnを表示
                    selectedItem = null;
                    foreach(Transform child in content)
                        SetSelectedVisual(child.gameObject, false);
                    
                    // インベントリからアイテムを削除
                    RemoveItemFromInventory(selectedItem);
                }
                else
                {
                    Debug.LogError("PlayerCarry component not found!");
                }
            }
            else if (selectedItem.itemType == ItemType.CookedMeat) // ← 追加：CookedMeatの処理
            {
                // CookedMeatを使用してHP回復
                Debug.Log("Attempting to use CookedMeat for healing");
                PlayerStatus playerStatus = FindObjectOfType<PlayerStatus>();
                if (playerStatus != null)
                {
                    int healAmount = selectedItem.value;
                    playerStatus.IncreaseHunger(healAmount); // HP回復
                    Debug.Log($"CookedMeat used! Healed {healAmount} hunger points");
                    
                    // アイテムの参照を保存
                    Items itemToRemove = selectedItem;
                    
                    // インベントリからアイテムを削除（先に実行）
                    RemoveItemFromInventory(itemToRemove);
                    
                    // アイテムを使用済みにする（後で実行）
                    useButton.SetActive(false);
                    backBtn.SetActive(true); // ← BackBtnを表示
                    selectedItem = null;
                    foreach(Transform child in content)
                        SetSelectedVisual(child.gameObject, false);
                }
                else
                {
                    Debug.LogError("PlayerStatus component not found!");
                }
            }
            else if (selectedItem.itemType == ItemType.Wood) // Woodのuseボタン処理
            {
                // 設定された数量分のcutTreeをプレイヤーの目の前に出す
                string itemKey = selectedItem.itemName;
                int quantityToUse = itemDisplayQuantities[itemKey];
                Debug.Log($"Woodアイテムを使用: {quantityToUse}個のcutTreeを生成します");
                
                for (int i = 0; i < quantityToUse; i++)
                {
                    SpawnCutTreeInFrontOfPlayer();
                }
                
                // 数量設定UIを非表示
                HideQuantityUI();
                
                // Woodアイテムを消費
                ConsumeItemQuantity(selectedItem, quantityToUse);
                
                // 選択状態をリセット
                selectedItem = null;
                foreach(Transform child in content) SetSelectedVisual(child.gameObject, false);
                
                // 両方のボタンを非表示
                useButton.SetActive(false);
                fireBtn.SetActive(false);
                
                Debug.Log($"{quantityToUse}個のcutTreeを生成しました");
            }
        }
        else
        {
            Debug.Log("No item selected");
        }
    }

    // FireBtnが押された時の処理
    public void OnFireButtonPressed()
    {
        Debug.Log("FireBtn pressed!");
        
        // Woodアイテムが選択されているかチェック
        if (selectedItem != null && selectedItem.itemType == ItemType.Wood)
        {
            // 設定された数量分のTreeFireを装備
            string itemKey = selectedItem.itemName;
            int quantityToUse = itemDisplayQuantities[itemKey];
            Debug.Log($"WoodアイテムでFireBtn使用: {quantityToUse}個分のTreeFireを装備します");
            
            PlayerCarry playerCarry = FindObjectOfType<PlayerCarry>();
            if (playerCarry != null)
            {
                // 数量分だけTreeFireを装備（実際の装備は1回だけだが、数量分の効果を表現）
                playerCarry.EquipTreeFire();
                Debug.Log($"TreeFire equipped via FireBtn! (数量: {quantityToUse})");
                
                // 数量設定UIを非表示
                HideQuantityUI();
                
                // Woodアイテムを消費
                ConsumeItemQuantity(selectedItem, quantityToUse);
                
                // 選択状態をリセット
                selectedItem = null;
                foreach(Transform child in content) SetSelectedVisual(child.gameObject, false);
                
                // 両方のボタンを非表示
                useButton.SetActive(false);
                fireBtn.SetActive(false);
                
                Debug.Log($"{quantityToUse}個分のTreeFire装備が完了しました");
            }
            else
            {
                Debug.LogError("PlayerCarry component not found!");
            }
        }
        else
        {
            Debug.Log("Woodアイテムが選択されていません");
        }
    }

    // 数量設定UIを表示
    void ShowQuantityUI(int maxQuantity)
    {
        Debug.Log($"ShowQuantityUI: 数量設定UIを表示しようとしています。selectedItem: {(selectedItem != null ? selectedItem.itemName : "null")}");
        
        if (quantityPanel != null && selectedItem != null)
        {
            quantityPanel.SetActive(true);
            string itemKey = selectedItem.itemName;
            selectedQuantity = itemDisplayQuantities[itemKey]; // 表示用数量を使用
            UpdateQuantityText();
            
            int maxQuantityFromItem = selectedItem.num > 0 ? selectedItem.num : 1; // ScriptableObjectのnumフィールドを最大値として使用
            Debug.Log($"ShowQuantityUI: {selectedItem.itemName}の数量設定UIを表示しました。現在の表示数量: {itemDisplayQuantities[itemKey]}, 最大数量: {maxQuantityFromItem}");
            
            // +/-ボタンの有効/無効を設定
            if (minusButton != null)
            {
                bool minusInteractable = itemDisplayQuantities[itemKey] > 1;
                minusButton.GetComponent<Button>().interactable = minusInteractable;
                Debug.Log($"ShowQuantityUI: マイナスボタンの有効状態: {minusInteractable}");
            }
            if (plusButton != null)
            {
                bool plusInteractable = itemDisplayQuantities[itemKey] < maxQuantityFromItem;
                plusButton.GetComponent<Button>().interactable = plusInteractable;
                Debug.Log($"ShowQuantityUI: プラスボタンの有効状態: {plusInteractable}");
            }
        }
        else
        {
            Debug.LogWarning($"ShowQuantityUI: quantityPanelまたはselectedItemがnullです。quantityPanel: {(quantityPanel != null ? "存在" : "null")}, selectedItem: {(selectedItem != null ? "存在" : "null")}");
        }
    }
    
    // 数量設定UIを非表示
    void HideQuantityUI()
    {
        if (quantityPanel != null)
        {
            quantityPanel.SetActive(false);
        }
    }
    
    // 数量テキストを更新
    void UpdateQuantityText()
    {
        if (quantityText != null)
        {
            quantityText.text = selectedQuantity.ToString();
            Debug.Log($"UpdateQuantityText: quantityTextを {selectedQuantity} に更新しました");
        }
        else
        {
            Debug.LogWarning("UpdateQuantityText: quantityTextがnullです");
        }
    }
    
    // マイナスボタンが押された時の処理
    public void OnMinusButtonPressed()
    {
        if (selectedItem != null)
        {
            string itemKey = selectedItem.itemName;
            int currentDisplayQuantity = itemDisplayQuantities[itemKey];
            int maxQuantity = selectedItem.num > 0 ? selectedItem.num : 1; // ScriptableObjectのnumフィールドを最大値として使用
            
            if (currentDisplayQuantity > 1)
            {
                itemDisplayQuantities[itemKey]--;
                UpdateSelectedItemNumText();
                
                // numTextの値を確認するログ
                Debug.Log($"マイナスボタン押下: {selectedItem.itemName}の表示数量が {currentDisplayQuantity} → {itemDisplayQuantities[itemKey]} に変更されました");
                
                // ボタンの有効/無効を更新
                if (minusButton != null)
                {
                    minusButton.GetComponent<Button>().interactable = itemDisplayQuantities[itemKey] > 1;
                }
                if (plusButton != null)
                {
                    plusButton.GetComponent<Button>().interactable = itemDisplayQuantities[itemKey] < maxQuantity;
                }
            }
        }
    }
    
    // プラスボタンが押された時の処理
    public void OnPlusButtonPressed()
    {
        Debug.Log("OnPlusButtonPressed: プラスボタンが押されました");
        
        if (selectedItem != null)
        {
            string itemKey = selectedItem.itemName;
            int currentDisplayQuantity = itemDisplayQuantities[itemKey];
            int maxQuantity = selectedItem.num > 0 ? selectedItem.num : 1; // ScriptableObjectのnumフィールドを最大値として使用
            
            Debug.Log($"OnPlusButtonPressed: 選択されたアイテム: {selectedItem.itemName}, 現在の表示数量: {currentDisplayQuantity}, 最大数量: {maxQuantity}");
            
            // 現在の表示数量が最大数量未満の場合のみ増加を許可
            if (currentDisplayQuantity < maxQuantity)
            {
                itemDisplayQuantities[itemKey]++;
                UpdateSelectedItemNumText();
                
                // numTextの値を確認するログ
                Debug.Log($"プラスボタン押下: {selectedItem.itemName}の表示数量が {currentDisplayQuantity} → {itemDisplayQuantities[itemKey]} に変更されました");
                
                // ボタンの有効/無効を更新
                if (minusButton != null)
                {
                    minusButton.GetComponent<Button>().interactable = true;
                }
                if (plusButton != null)
                {
                    plusButton.GetComponent<Button>().interactable = itemDisplayQuantities[itemKey] < maxQuantity;
                }
            }
            else
            {
                Debug.Log($"OnPlusButtonPressed: 既に最大数量 {maxQuantity} に達しているため、増加できません");
            }
        }
        else
        {
            Debug.LogWarning("OnPlusButtonPressed: selectedItemがnullです");
        }
    }
    
    // 選択されたアイテムのnumTextを更新
    void UpdateSelectedItemNumText()
    {
        if (selectedItem == null) return;
        
        // 選択されたアイテムのUI要素を探してnumTextを更新
        foreach (Transform child in content)
        {
            // アイテム名で一致するものを探す
            Text nameText = child.Find("ItemName")?.GetComponent<Text>();
            if (nameText != null && nameText.text == selectedItem.itemName)
            {
                // numTextを更新
                Transform numTextTransform = child.Find("numText");
                if (numTextTransform != null)
                {
                    TextMeshProUGUI numText = numTextTransform.GetComponent<TextMeshProUGUI>();
                    if (numText != null)
                    {
                        int currentDisplayQuantity = itemDisplayQuantities[selectedItem.itemName];
                        numText.text = $"×{currentDisplayQuantity}";
                        Debug.Log($"UpdateSelectedItemNumText: {selectedItem.itemName}のnumTextを ×{currentDisplayQuantity} に更新しました");
                    }
                }
                break;
            }
        }
    }
    
    // アイテムの最大数量を取得
    int GetMaxQuantity(Items item)
    {
        if (item == null) return 1;
        
        // ScriptableObjectの設定値を基準にする
        // もしnumフィールドが0以下の場合は、デフォルト値として100を設定
        int maxQuantity = item.num > 0 ? item.num : 100;
        
        Debug.Log($"GetMaxQuantity: {item.itemName}の最大数量: {maxQuantity} (ScriptableObjectの設定値: {item.num})");
        return maxQuantity;
    }
    
    // 確認ボタンが押された時の処理
    public void OnConfirmButtonPressed()
    {
        Debug.Log($"数量 {selectedQuantity} でアイテム {selectedItem.itemName} を使用します");
        
        // 数量設定UIを非表示
        HideQuantityUI();
        
        // 選択された数量でアイテムを使用
        UseSelectedItemWithQuantity();
    }
    
    // 選択された数量でアイテムを使用
    void UseSelectedItemWithQuantity()
    {
        if (selectedItem == null) return;
        
        // 選択された数量分のアイテムを消費
        for (int i = 0; i < selectedQuantity; i++)
        {
            RemoveItemFromInventory(selectedItem);
        }
        
        // 選択状態をリセット
        selectedItem = null;
        foreach(Transform child in content) SetSelectedVisual(child.gameObject, false);
        
        // ボタンを非表示
        useButton.SetActive(false);
        fireBtn.SetActive(false);
        backBtn.SetActive(true);
    }

    // アイテムが選択された時の処理
    public void OnItemSelected(Items item)
    {
        Debug.Log("OnItemSelected");
        selectedItem = item;
        
        // 選択されたアイテムの種類に応じてボタンを表示/非表示
        if (item.itemType == ItemType.Spear || item.itemType == ItemType.knife || 
            item.itemType == ItemType.Axe || item.itemType == ItemType.Meat || 
            item.itemType == ItemType.CookedMeat) // Woodを削除
        {
            useButton.SetActive(true);
            backBtn.SetActive(false); // 選択時はBackBtnを非表示
            fireBtn.SetActive(false); // FireBtnを非表示
        }
        else if (item.itemType == ItemType.BlueBerry)
        {
            useButton.SetActive(true);
            backBtn.SetActive(false); // 選択時はBackBtnを非表示
            fireBtn.SetActive(false); // FireBtnを非表示
        }
        else if (item.itemType == ItemType.Wood) // Wood専用の処理
        {
            Debug.Log("Woodアイテムが選択されています");
            useButton.SetActive(true); // Useボタンを表示
            backBtn.SetActive(false);
            fireBtn.SetActive(true); // FireBtnも表示
        }
        else
        {
            useButton.SetActive(false);
            backBtn.SetActive(false);
            fireBtn.SetActive(false); // FireBtnを非表示
        }
        
        // 選択されたアイテムの視覚的表示を更新
        foreach(Transform child in content)
        {
            SetSelectedVisual(child.gameObject, false);
        }
        
        // 選択されたアイテムの視覚的表示を有効化
        Transform selectedItemTransform = content.Find(item.itemName);
        if (selectedItemTransform != null)
        {
            SetSelectedVisual(selectedItemTransform.gameObject, true);
        }
    }

    // BackBtnが押された時の処理
    public void OnBackButtonPressed()
    {
        Debug.Log("Back button pressed");
        
        // 装備中のアイテムを解除
        UnequipAllItems();
        
        // 選択状態をリセット
        selectedItem = null;
        useButton.SetActive(false);
        backBtn.SetActive(false);
        
        // 選択されたアイテムの視覚的表示をリセット
        foreach(Transform child in content)
        {
            SetSelectedVisual(child.gameObject, false);
        }
        
        Debug.Log("Selection reset and items unequipped");
    }

    // 装備中のアイテムを全て解除
    private void UnequipAllItems()
    {
        // Spearを解除
        RightArms rightArms = FindObjectOfType<RightArms>();
        if (rightArms != null && rightArms.HasSpear())
        {
            rightArms.DropSpear();
            Debug.Log("Spear unequipped");
        }
        
        // KnifeとAxeを解除
        PlayerCarry playerCarry = FindObjectOfType<PlayerCarry>();
        if (playerCarry != null)
        {
            playerCarry.UnequipAllItems();
        }
    }

    // インベントリからアイテムを削除
    private void RemoveItemFromInventory(Items item)
    {
        if (item == null) return;
        
        // インベントリマネージャーからアイテムを削除
        InventoryManager inventoryManager = FindObjectOfType<InventoryManager>();
        if (inventoryManager != null)
        {
            // InventoryManagerのRemoveメソッドを呼び出し
            // このメソッド内で既にRefreshUIが呼ばれている
            inventoryManager.Remove(item);
            Debug.Log($"Item {item.itemName} removed from inventory");
            
            // RefreshUIは既にRemoveメソッド内で呼ばれているので不要
            // List<Items> currentItems = inventoryManager.GetItems();
            // RefreshUI(currentItems);
        }
    }
    
    // 指定された数量分だけアイテムを消費し、残りの数量を表示する
    private void ConsumeItemQuantity(Items item, int quantityToConsume)
    {
        if (item == null) return;
        
        string itemKey = item.itemName;
        int currentDisplayQuantity = itemDisplayQuantities[itemKey];
        
        Debug.Log($"ConsumeItemQuantity: {item.itemName}の数量を{currentDisplayQuantity}から{quantityToConsume}個消費します");
        
        // 実際のインベントリ内のアイテム数を取得
        InventoryManager inventoryManager = FindObjectOfType<InventoryManager>();
        if (inventoryManager == null)
        {
            Debug.LogError("InventoryManagerが見つかりません");
            return;
        }
        
        // インベントリ内の該当アイテムの数をカウント
        int actualInventoryCount = 0;
        List<Items> itemsToRemove = new List<Items>();
        
        foreach (var invItem in inventoryManager.items)
        {
            if (invItem.itemName == item.itemName)
            {
                actualInventoryCount++;
                if (itemsToRemove.Count < quantityToConsume)
                {
                    itemsToRemove.Add(invItem);
                }
            }
        }
        
        Debug.Log($"ConsumeItemQuantity: インベントリ内の実際の{item.itemName}の数: {actualInventoryCount}, 消費する数: {quantityToConsume}");
        
        // 設定した数量分だけインベントリから削除
        // foreach (var itemToRemove in itemsToRemove)
        // {
        //     inventoryManager.Remove(itemToRemove);
        //     Debug.Log($"ConsumeItemQuantity: {item.itemName}を1個削除しました");
        // }
        
        // 残りの数量を計算
        // 1回目だけはScriptableObjectの設定値（最大値）を使用、2回目以降は現在の表示用数量を使用
        int currentMaxQuantity;
        
        // 初回使用かどうかをチェック
        if (!itemFirstUseFlags.ContainsKey(itemKey) || !itemFirstUseFlags[itemKey])
        {
            // 初回使用の場合は、ScriptableObjectの設定値を使用
            currentMaxQuantity = item.num > 0 ? item.num : 1;
            itemFirstUseFlags[itemKey] = true; // 初回使用フラグを設定
            Debug.Log($"ConsumeItemQuantity: {item.itemName}の初回使用 - ScriptableObjectの設定値: {currentMaxQuantity}");
            Debug.Log($"ConsumeItemQuantity: 初回使用フラグを設定: itemFirstUseFlags[{itemKey}] = true");
        }
        else
        {
            // 2回目以降は、現在の表示用数量を使用
            currentMaxQuantity = itemDisplayQuantities[itemKey];
            Debug.Log($"ConsumeItemQuantity: {item.itemName}の2回目以降 - 現在の表示用数量: {currentMaxQuantity}");
            Debug.Log($"ConsumeItemQuantity: 初回使用フラグの状態: itemFirstUseFlags[{itemKey}] = {itemFirstUseFlags[itemKey]}");
        }
        
        int remainingQuantity = currentMaxQuantity - quantityToConsume;
        
        Debug.Log($"ConsumeItemQuantity: {item.itemName}の現在の数量: {currentMaxQuantity}, 使用数量: {quantityToConsume}, 残り数量: {remainingQuantity}");
        
        if (remainingQuantity <= 0)
        {
            // 残りが0以下になった場合は、表示用数量も0に設定
            itemDisplayQuantities[itemKey] = 0;
            Debug.Log($"ConsumeItemQuantity: {item.itemName}の残り数量: 0 (現在の数量に達しました)");
            Debug.Log($"ConsumeItemQuantity: itemDisplayQuantities[{itemKey}]を0に設定しました");
            
            // UIの表示を更新
            UpdateItemDisplayQuantity(itemKey, 0);
        }
        else
        {
            // 残りがある場合は、表示用数量を更新
            itemDisplayQuantities[itemKey] = remainingQuantity;
            Debug.Log($"ConsumeItemQuantity: {item.itemName}の残り数量: {remainingQuantity}");
            Debug.Log($"ConsumeItemQuantity: itemDisplayQuantities[{itemKey}]を{remainingQuantity}に設定しました");
            
            // UIの表示を更新
            UpdateItemDisplayQuantity(itemKey, remainingQuantity);
        }
        
        Debug.Log($"ConsumeItemQuantity: 終了時のitemDisplayQuantities[{itemKey}] = {itemDisplayQuantities[itemKey]}");
        Debug.Log($"ConsumeItemQuantity: 終了時の初回使用フラグ: itemFirstUseFlags[{itemKey}] = {itemFirstUseFlags[itemKey]}");
    }
    
    // 指定されたアイテムの表示数量を更新
    private void UpdateItemDisplayQuantity(string itemKey, int newQuantity)
    {
        // インベントリUI内の該当アイテムのnumTextを更新
        foreach (Transform child in content)
        {
            Text nameText = child.Find("ItemName")?.GetComponent<Text>();
            if (nameText != null && nameText.text == itemKey)
            {
                Transform numTextTransform = child.Find("numText");
                if (numTextTransform != null)
                {
                    TextMeshProUGUI numText = numTextTransform.GetComponent<TextMeshProUGUI>();
                    if (numText != null)
                    {
                        numText.text = $"×{newQuantity}";
                        Debug.Log($"UpdateItemDisplayQuantity: {itemKey}のnumTextを ×{newQuantity} に更新しました");
                    }
                }
                break;
            }
        }
    }
    
    // cutTreeプレハブをプレイヤーの目の前に出すメソッド
    private void SpawnCutTreeInFrontOfPlayer()
    {
        if (cutTreePrefab == null)
        {
            Debug.LogError("cutTreePrefabが設定されていません！");
            return;
        }
        
        // プレイヤーを探す
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Playerタグのオブジェクトが見つかりません！");
            return;
        }
        
        // プレイヤーの位置と向きを取得
        Vector3 playerPosition = player.transform.position;
        Vector3 playerForward = player.transform.forward;
        
        // プレイヤーの目の前の位置を計算（高さはプレイヤーと同じ）
        Vector3 spawnPosition = playerPosition + (playerForward * 0.5f); // 前方向に0.5m
        
        // 高さはプレイヤーと同じにする（地面に固定しない）
        spawnPosition.y = playerPosition.y;
        
        // 位置情報をコンソールに出力
        Debug.Log($"=== cutTree生成位置情報 ===");
        Debug.Log($"プレイヤー位置: {playerPosition}");
        Debug.Log($"プレイヤーの向き: {playerForward}");
        Debug.Log($"計算された生成位置: {spawnPosition}");
        Debug.Log($"プレイヤーと生成位置の距離: {Vector3.Distance(playerPosition, spawnPosition)}");
        Debug.Log($"================================");
        
        // cutTreeプレハブを生成（Cloneではなく通常のGameObjectとして）
        GameObject spawnedCutTree = Instantiate(cutTreePrefab, spawnPosition, Quaternion.identity);
        
        // Cloneの名前を通常のGameObject名に変更
        spawnedCutTree.name = "cutTree_" + System.DateTime.Now.ToString("HHmmss");
        
        // シーン内の固定オブジェクトとして管理（DontDestroyOnLoadは使用しない）
        // これにより、プレイを終了してもシーン内に残り続ける
        
        // 生成されたcutTreeにDragObjectスクリプトを追加（必要に応じて）
        if (spawnedCutTree.GetComponent<DragObject>() == null)
        {
            spawnedCutTree.AddComponent<DragObject>();
        }
        
        Debug.Log($"cutTreeをプレイヤーの目の前に生成しました: {spawnPosition}");
        Debug.Log("cutTreeはシーン内の固定オブジェクトとして生成されました（プレイ終了後も残ります）");
    }
}
