using UnityEngine;

public class SpearUse : MonoBehaviour
{
public GameObject spearPrefab;
public Transform rightHandTransform;  // プレイヤーの右手ボーン
public Transform spearSpawnPoint;
private bool isHoldingSpear = false;
private GameObject currentSpear;

void Update() {
    if (isHoldingSpear) {
        ThrowSpear();
    }
}

public void PickUpSpear(GameObject spearPrefab) {
    if(currentSpear != null) Destroy(currentSpear);
    isHoldingSpear = true;

    currentSpear = Instantiate(spearPrefab, rightHandTransform);
    currentSpear.transform.localPosition = Vector3.zero;    // 位置調整
    currentSpear.transform.localRotation = Quaternion.identity; // 回転調整
    // やりモデルを手元に表示など
}

void ThrowSpear() {
    Debug.Log("ThrowSpear loaded");
    isHoldingSpear = false;
    // もし手持ちモデルがあれば消す
    GameObject spear = Instantiate(spearPrefab, spearSpawnPoint.position, Camera.main.transform.rotation);
    Rigidbody rb = spear.GetComponent<Rigidbody>();
    rb.AddForce(Camera.main.transform.forward, ForceMode.Impulse);
}    
}
