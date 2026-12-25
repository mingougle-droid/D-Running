using UnityEngine;

public class GasBlade : MonoBehaviour
{
    [Header("円の中心")]

    // HierarchyのCircleCenterを設定する
    // ガス刃が伸びる方向を決めるために使う
    [SerializeField]
    private Transform circleCenter;


    [Header("移動設定")]

    // ガス刃が伸びる速度
    [SerializeField]
    private float extendSpeed = 4f;

    // ガス刃が引っ込む速度
    [SerializeField]
    private float retractSpeed = 4f;

    // 初期位置から、どれだけ内側へ伸びるか
    [SerializeField]
    private float extendDistance = 3f;

    // 最大まで伸びた状態で停止する時間
    [SerializeField]
    private float waitTime = 0.3f;


    [Header("向きの調整")]

    // 元画像の刃先と進行方向がずれている場合に使う
    // 0、90、-90、180などを試す
    [SerializeField]
    private float angleOffset = 0f;


    // ガス刃が最初に置かれていた位置
    private Vector3 startPosition;

    // 最大まで伸びたときの位置
    private Vector3 extendedPosition;

    // 円の中心へ向かう方向
    private Vector2 extendDirection;

    // 現在の動作状態
    private GasBladeState currentState;

    // 最大まで伸びた後の待機時間を数える
    private float waitTimer;


    // ガス刃の状態
    private enum GasBladeState
    {
        Extending,  // 伸びている
        Waiting,    // 最大位置で停止している
        Retracting  // 引っ込んでいる
    }


    private void Start()
    {
        // PrefabではCircleCenterを直接登録できないため、
        // 未設定ならHierarchyから名前で探す
        if (circleCenter == null)
        {
            GameObject centerObject = GameObject.Find("サークルの中心");

            if (centerObject != null)
            {
                circleCenter = centerObject.transform;
            }
        }

        // 探しても見つからなかった場合は停止する
        if (circleCenter == null)
        {
            Debug.LogError(
                "CircleCenterが見つかりません。" +
                "Hierarchyの名前を確認してください。"
            );

            enabled = false;
            return;
        }


        // 現在位置を、戻る場所として保存する
        startPosition = transform.position;


        /*
         * ガス刃の位置から円の中心へ向かう方向を計算する。
         *
         * 中心位置 - ガス刃の位置
         * ＝ 中心へ向かう方向
         */
        extendDirection =
            (
                (Vector2)circleCenter.position
                - (Vector2)startPosition
            ).normalized;


        /*
         * 最大まで伸びたときの位置を計算する。
         *
         * 初期位置
         * ＋
         * 中心方向 × 伸びる距離
         */
        extendedPosition =
            startPosition
            + (Vector3)(extendDirection * extendDistance);


        // 進行方向を角度へ変換する
        float directionAngle =
            Mathf.Atan2(
                extendDirection.y,
                extendDirection.x
            )
            * Mathf.Rad2Deg;


        // 刃先が中心側を向くように回転する
        transform.rotation =
            Quaternion.Euler(
                0f,
                0f,
                directionAngle + angleOffset
            );


        // 最初は伸びる状態
        currentState = GasBladeState.Extending;
    }


    private void Update()
    {
        // 現在の状態に応じて処理を変える
        switch (currentState)
        {
            case GasBladeState.Extending:
                Extend();
                break;

            case GasBladeState.Waiting:
                Wait();
                break;

            case GasBladeState.Retracting:
                Retract();
                break;
        }
    }


    private void Extend()
    {
        /*
         * 現在位置から最大位置へ移動する。
         *
         * MoveTowardsを使うことで、
         * 最大位置を通り過ぎず、正確に停止する。
         */
        transform.position =
            Vector3.MoveTowards(
                transform.position,
                extendedPosition,
                extendSpeed * Time.deltaTime
            );


        // 最大位置へ到着したら、待機状態へ移る
        if (Vector3.Distance(
                transform.position,
                extendedPosition
            ) < 0.01f)
        {
            transform.position = extendedPosition;

            currentState = GasBladeState.Waiting;
            waitTimer = waitTime;
        }
    }


    private void Wait()
    {
        // 待機時間を少しずつ減らす
        waitTimer -= Time.deltaTime;


        // 待機時間が終了したら、引っ込む状態へ移る
        if (waitTimer <= 0f)
        {
            currentState = GasBladeState.Retracting;
        }
    }


    private void Retract()
    {
        // 最大位置から初期位置へ戻る
        transform.position =
            Vector3.MoveTowards(
                transform.position,
                startPosition,
                retractSpeed * Time.deltaTime
            );


        // 元の位置まで戻ったら削除する
        if (Vector3.Distance(
                transform.position,
                startPosition
            ) < 0.01f)
        {
            transform.position = startPosition;

            Destroy(gameObject);
        }
    }
}