using UnityEngine;

public class DeerMoving : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public Vector2 xRange = new Vector2(-50f, 50f); // X座標の最小・最大
    public Vector2 zRange = new Vector2(-50f, 50f); // Z座標の最小・最大
    public float turnSpeed = 180f; // 回転速度（度/秒）

    [Header("Ground Following")]
    public float footOffset = 0.1f;    // 地面から少し浮かす
    public float upSnapSpeed = 2f;     // 上方向はゆっくり
    public float downSnapSpeed = 20f;  // 下方向はすばやく吸着
    public float rayHeight = 2f;       // レイ開始の頭上余裕
    public float rayLength = 6f;       // レイ長さ
    public LayerMask groundMask;

    private Vector3 moveDir;

    void Start()
    {
        // 最初は前方方向で開始
        moveDir = transform.forward;
    }

    void Update()
    {
        // 範囲外チェックと回転処理
        if (transform.position.x < xRange.x || transform.position.x > xRange.y ||
            transform.position.z < zRange.x || transform.position.z > zRange.y)
        {
            // 180°回転（即時）
            transform.Rotate(0f, 180f, 0f);
            // 新しい前方方向を更新
            moveDir = transform.forward;
        }

        // 地形追従処理
        var origin = transform.position + Vector3.up * rayHeight;

        // 自分のレイヤを当たらないようにしたい場合は、レイヤ分け推奨
        if (Physics.Raycast(origin, Vector3.down, out var hit, rayLength, groundMask,
                            QueryTriggerInteraction.Ignore))
        {
            // 斜面に沿って進む（水平ではなく、法線で投影）
            var alongSlope = Vector3.ProjectOnPlane(moveDir, hit.normal).normalized;
            transform.position += alongSlope * moveSpeed * Time.deltaTime;

            // 高さは"方向別に"追従速度を変える
            float targetY = hit.point.y + footOffset;
            var pos = transform.position;
            float snapSpeed = (targetY > pos.y) ? upSnapSpeed : downSnapSpeed;
            pos.y = Mathf.MoveTowards(pos.y, targetY, snapSpeed * Time.deltaTime);
            transform.position = pos;

            // （必要なら）体の向きを斜面に合わせる
            // transform.rotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation;
        }
        else
        {
            // 地面が見つからない時は何もしない/ゆっくり落とす等
        }
    }
}
