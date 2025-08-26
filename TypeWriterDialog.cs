using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Playables;

public class TypeWriterDialog : MonoBehaviour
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

    [Header("アラーム設定")]
    public AudioSource alarmSound;           // アラーム音のAudioSource
    public float alarmDelay = 1f;           // セリフ消去からアラーム開始までの遅延時間
    public float alarmDuration = 3f;        // アラーム音の再生時間
    public float timelineStartDelay = 2f;   // アラーム終了からタイムライン開始までの遅延時間

    [SerializeField] PlayableDirector TimeLineTest;
    [SerializeField] GameObject TimeWriterUI;  // TimeWriterUIを追加
    [SerializeField] GameObject TimeWriterOpeningUI;  // 2つ目のタイプライターUI

    int index = -1;
    bool isTyping = false;
    string currentLine;
    Coroutine typingCo;
    bool allLinesFinished = false;  // 全セリフ終了フラグを追加
    bool alarmSequenceStarted = false;     // アラームシーケンス開始フラグ

    void Awake()
    {
        if (typeText) typeText.text = "";
        if (Image) {
            Color color = Image.color;
            color.a = 1f;
            Image.color = color;
        }
    }

    void Start()
    {
        // タイムライン終了時のイベントを設定
        if (TimeLineTest != null)
        {
            TimeLineTest.stopped += OnTimelineStopped;
        }
    }

    void OnDestroy()
    {
        // イベントの解除
        if (TimeLineTest != null)
        {
            TimeLineTest.stopped -= OnTimelineStopped;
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
            else if (allLinesFinished && !alarmSequenceStarted)  // 全セリフ終了後でアラームシーケンス未開始なら
            {
                StartAlarmSequence();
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
            Debug.Log("1つ目のタイプライター終了。アラームシーケンス開始待機中...");
            return;
        }

        currentLine = lines[index];
        if (typingCo != null) StopCoroutine(typingCo);
        typingCo = StartCoroutine(TypeRoutine(currentLine));
    }

    // アラームシーケンスを開始
    void StartAlarmSequence()
    {
        if (alarmSequenceStarted) return;
        
        alarmSequenceStarted = true;
        StartCoroutine(AlarmSequenceRoutine());
    }

    // アラームシーケンスのコルーチン
    IEnumerator AlarmSequenceRoutine()
    {
        Debug.Log("アラームシーケンス開始");
        
        // セリフを消去
        if (typeText) typeText.text = "";
        
        // 画面を真っ暗にする
        if (Image)
        {
            Color color = Image.color;
            color.a = 1f; // 完全に黒く
            Image.color = color;
        }
        
        // 指定された遅延時間待つ
        yield return new WaitForSeconds(alarmDelay);
        
        // アラーム音を鳴らす
        if (alarmSound)
        {
            alarmSound.Play();
            Debug.Log("アラーム音再生開始");
        }
        else
        {
            Debug.LogWarning("アラーム音のAudioSourceが設定されていません");
        }
        
        // アラーム音の再生時間待つ
        yield return new WaitForSeconds(alarmDuration);
        
        // アラーム音を停止
        if (alarmSound && alarmSound.isPlaying)
        {
            alarmSound.Stop();
        }
        
        // 指定された遅延時間後にタイムラインを自動開始
        yield return new WaitForSeconds(timelineStartDelay);
        
        Debug.Log("アラームシーケンス終了。タイムライン開始");
        
        // タイムラインを自動開始
        PlayTimeline();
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

    // タイムライン再生メソッド
    void PlayTimeline()
    {
        if (TimeLineTest != null)
        {
            TimeLineTest.Play();
            Debug.Log("Timeline started playing!");
        }
        else
        {
            Debug.LogWarning("TimeLineTest is not assigned!");
        }

        // TimeWriterUIを非表示にする
        if (TimeWriterUI != null)
        {
            TimeWriterUI.SetActive(false);
            Debug.Log("TimeWriterUI hidden!");
        }
        else
        {
            Debug.LogWarning("TimeWriterUI is not assigned!");
        }
    }

    private void OnTimelineStopped(PlayableDirector director)
    {
        Debug.Log("Timeline stopped!");
        // タイムラインが停止したら、2つ目のタイプライターUIを表示
        if (TimeWriterOpeningUI != null)
        {
            TimeWriterOpeningUI.SetActive(true);
            Debug.Log("2つ目のタイプライターUIを表示しました");
        }
        else
        {
            Debug.LogWarning("TimeWriterOpeningUI is not assigned!");
        }
    }
}
