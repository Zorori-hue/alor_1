using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.UI;

public class SecondTypeWriterDialog : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI typeText;          // 表示先
    public Image Image;                        // 黒背景(フェード用・任意)

    [Header("Lines")]
    [TextArea(2,5)] public List<string> lines = new();
    public float charsPerSecond = 28f;        // 1秒あたり表示する文字数
    public AudioSource tick;                  // 1文字SE(任意)

    [Header("Input")]
    public KeyCode advanceKey = KeyCode.Space;
    public bool clickAnywhere = true;

    [Header("Events")]
    public UnityEvent onAllLinesFinished;

    [Header("プレイヤー制御")]
    public GameObject player;  // プレイヤーオブジェクト

    

    int index = -1;
    bool isTyping = false;
    string currentLine;
    Coroutine typingCo;
    bool allLinesFinished = false;  // 全セリフ終了フラグを追加

    void Awake()
    {
        if (typeText) typeText.text = "";
        if (Image) {
            Color color = Image.color;
            color.a = 1f;
            Image.color = color;
        }
    }

    void OnEnable()
    {
        NextLine();
    }

    void Update()
    {
        if (clickAnywhere && Input.GetMouseButtonDown(0) ||
            Input.GetKeyDown(advanceKey))
        {
            if (isTyping)        // タイピング中なら一気に全文表示
            {
                StopTypingAndShowFull();
            }
            else if (allLinesFinished)  // 全セリフ終了後
            {
                OnSecondTypeWriterFinished();
            }
            else                 // 次のセリフへ
            {
                NextLine();
            }
        }
    }

    void NextLine()
    {
        index++;
        if (index >= lines.Count)
        {
            allLinesFinished = true;  // 全セリフ終了フラグを設定
            onAllLinesFinished?.Invoke();
            return;
        }

        currentLine = lines[index];
        if (typingCo != null) StopCoroutine(typingCo);
        typingCo = StartCoroutine(TypeRoutine(currentLine));
    }

    IEnumerator TypeRoutine(string line)
    {
        isTyping = true;
        typeText.text = "";
        float delay = 1f / Mathf.Max(1f, charsPerSecond);

        // RichText（<color>など）は一気に出す
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '<')  // リッチテキストタグをスキップ
            {
                int close = line.IndexOf('>', i);
                if (close != -1)
                {
                    typeText.text += line.Substring(i, close - i + 1);
                    i = close;
                    continue;
                }
            }

            typeText.text += line[i];

            if (tick) tick.PlayOneShot(tick.clip);

            yield return new WaitForSeconds(delay);
        }

        isTyping = false;
    }

    void StopTypingAndShowFull()
    {
        if (typingCo != null) StopCoroutine(typingCo);
        typeText.text = currentLine;
        isTyping = false;
    }

    // 2つ目のタイプライター終了時の処理
    void OnSecondTypeWriterFinished()
    {
        Debug.Log("2つ目のタイプライター終了");
        
        // プレイヤーを有効化
        if (player != null)
        {
            player.SetActive(true);
            Debug.Log("プレイヤーを有効化しました");
        }
        
        // このUIを非表示にしてプレイ画面に切り替わる
        gameObject.SetActive(false);
        Debug.Log("2つ目のタイプライターUIを非表示。プレイ画面に切り替わります");
    }
}
