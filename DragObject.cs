using UnityEngine;
using System.Collections.Generic;

public class DragObject : MonoBehaviour
{
    private bool isSelected = false;
    public float moveSpeed = 0.5f;
    public float rotateSpeed = 45f;
    
    // 元のスケールとマテリアルを保存
    private Vector3 originalScale;
    private Renderer objectRenderer;
    private Material originalMaterial;        // 元のマテリアルを保存
    private Color originalColor;             // 元の色を保存
    
    // 履歴管理（各オブジェクト固有）
    private List<TransformState> history = new List<TransformState>();
    private int currentHistoryIndex = -1;
    private const int maxHistorySize = 20;
    
    // 操作状態の追跡
    private bool isMoving = false;
    private bool isRotating = false;
    private Vector3 lastSavedPosition;
    private Quaternion lastSavedRotation;
    private Vector3 lastSavedScale;
    
    // 履歴に保存する状態
    [System.Serializable]
    public class TransformState
    {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public float timestamp;
        
        public TransformState(Vector3 pos, Quaternion rot, Vector3 scl)
        {
            position = pos;
            rotation = rot;
            scale = scl;
            timestamp = Time.time;
        }
    }

    void Start()
    {
        originalScale = transform.localScale;
        objectRenderer = GetComponent<Renderer>();
        
        // 元のマテリアルと色を保存
        if (objectRenderer != null)
        {
            originalMaterial = objectRenderer.material;
            originalColor = originalMaterial.color;
            Debug.Log($"{gameObject.name} の元の色: {originalColor}");
        }
        
        // 初期状態を履歴に保存
        SaveCurrentState();
        
        Debug.Log($"DragObject Start - {gameObject.name}, Scale: {originalScale}");
    }

    void Update()
    {
        if (isSelected)
        {
            bool isControlPressed = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            
            if (isControlPressed)
            {
                HandleRotation();
            }
            else
            {
                HandleMovement();
            }
            
            // Bキーでバック
            if (Input.GetKeyDown(KeyCode.B))
            {
                Undo();
            }
            
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Deselect();
            }
        }
    }

    void HandleMovement()
    {
        Vector3 move = Vector3.zero;
        bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        if (Input.GetKey(KeyCode.X))
        {
            move.x = shift ? -moveSpeed : moveSpeed;
        }
        else if (Input.GetKey(KeyCode.Y))
        {
            move.y = shift ? -moveSpeed : moveSpeed;
        }
        else if (Input.GetKey(KeyCode.Z))
        {
            move.z = shift ? -moveSpeed : moveSpeed;
        }

        if (move != Vector3.zero)
        {
            transform.position += move;
            
            // 移動開始時
            if (!isMoving)
            {
                isMoving = true;
                lastSavedPosition = transform.position - move; // 移動前の位置を保存
                lastSavedRotation = transform.rotation;
                lastSavedScale = transform.localScale;
            }
        }
        else
        {
            // 移動終了時（キーを離した時）
            if (isMoving)
            {
                isMoving = false;
                SaveCurrentState();
            }
        }
    }

    void HandleRotation()
    {
        Vector3 rotation = Vector3.zero;
        bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        if (Input.GetKey(KeyCode.X))
        {
            rotation.x = shift ? -rotateSpeed : rotateSpeed;
        }
        else if (Input.GetKey(KeyCode.Y))
        {
            rotation.y = shift ? -rotateSpeed : rotateSpeed;
        }
        else if (Input.GetKey(KeyCode.Z))
        {
            rotation.z = shift ? -rotateSpeed : rotateSpeed;
        }

        if (rotation != Vector3.zero)
        {
            transform.Rotate(rotation * Time.deltaTime, Space.World);
            
            // 回転開始時
            if (!isRotating)
            {
                isRotating = true;
                lastSavedPosition = transform.position;
                lastSavedRotation = transform.rotation;
                lastSavedScale = transform.localScale;
            }
        }
        else
        {
            // 回転終了時（キーを離した時）
            if (isRotating)
            {
                isRotating = false;
                SaveCurrentState();
            }
        }
    }

    // 現在の状態を履歴に保存（このオブジェクト固有）
    void SaveCurrentState()
    {
        TransformState newState = new TransformState(
            transform.position,
            transform.rotation,
            transform.localScale
        );
        
        // 現在位置より後の履歴を削除
        if (currentHistoryIndex < history.Count - 1)
        {
            history.RemoveRange(currentHistoryIndex + 1, history.Count - currentHistoryIndex - 1);
        }
        
        // 新しい状態を追加
        history.Add(newState);
        currentHistoryIndex = history.Count - 1;
        
        // 履歴サイズを制限
        if (history.Count > maxHistorySize)
        {
            history.RemoveAt(0);
            currentHistoryIndex--;
        }
        
        Debug.Log($"{gameObject.name} の状態を保存: Position={transform.position}, Rotation={transform.rotation.eulerAngles}");
    }

    // 1つ前に戻す（このオブジェクト固有の履歴）
    public void Undo()
    {
        if (currentHistoryIndex > 0)
        {
            currentHistoryIndex--;
            TransformState previousState = history[currentHistoryIndex];
            
            transform.position = previousState.position;
            transform.rotation = previousState.rotation;
            transform.localScale = previousState.scale;
            
            Debug.Log($"{gameObject.name} を1つ前に戻しました: Position={previousState.position}, Rotation={previousState.rotation.eulerAngles}");
        }
        else
        {
            Debug.Log($"{gameObject.name} の履歴がありません");
        }
    }

    // 履歴をクリア（このオブジェクト固有）
    public void ClearHistory()
    {
        history.Clear();
        currentHistoryIndex = -1;
    }

    void OnMouseDown()
    {
        Debug.Log($"OnMouseDown called on {gameObject.name}");
        
        DeselectAllObjects();
        isSelected = true;
        
        if (objectRenderer != null)
        {
            // 選択時はオレンジ色に変更
            objectRenderer.material.color = Color.orange;
        }
        
        Debug.Log($"{gameObject.name} が選択されました");
    }

    void OnMouseUp()
    {
        // 何もしない
    }

    void DeselectAllObjects()
    {
        DragObject[] allDragObjects = FindObjectsOfType<DragObject>();
        
        foreach (DragObject obj in allDragObjects)
        {
            if (obj != this)
            {
                obj.Deselect();
            }
        }
    }

    public void Deselect()
    {
        isSelected = false;
        
        if (objectRenderer != null)
        {
            // 元の色に戻す（白ではなく、保存した元の色）
            objectRenderer.material.color = originalColor;
            Debug.Log($"{gameObject.name} の色を元に戻しました: {originalColor}");
        }
        
        transform.localScale = originalScale;
        
        Debug.Log($"{gameObject.name} の選択が解除されました");
    }

    public bool IsSelected()
    {
        return isSelected;
    }
}
