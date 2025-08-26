using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Playables;

public class TypeWriterOpening : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI TypeWriterOpeningText;          // 表示先
    public Image Image;                   // 黒背景(フェード用・任意)

    [Header("Lines")]
    [TextArea(2,5)] public List<string> lines = new();
    public float charsPerSecond = 28f;       // 1秒あたり表示する文字数
    public AudioSource tick;                 // 1文字SE(任意)

    [Header("Input")]
    public KeyCode advanceKey = KeyCode.Space;
    public bool clickAnywhere = true;

    [Header("Events")]
    public UnityEvent onAllLinesFinished;

    [SerializeField] GameObject TimeWriterUI;  // TimeWriterUIを追加
    [SerializeField] GameObject TimeWriterOpeningUI; 

    int index = -1;
    bool isTyping = false;
    string currentLine;
    Coroutine typingCo;
    bool allLinesFinished = false;  // 全セリフ終了フラグを追加

    void Awake()
    {
        if (TypeWriterOpeningText) TypeWriterOpeningText.text = "";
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
            
            // 全セリフ終了時にGameObjectを非表示にする
            TimeWriterOpeningUI.SetActive(false);
            Debug.Log("TypeWriterOpening completed and hidden!");
            
            return;
        }

        currentLine = lines[index];
        if (typingCo != null) StopCoroutine(typingCo);
        typingCo = StartCoroutine(TypeRoutine(currentLine));
    }

    IEnumerator TypeRoutine(string line)
    {
        
        isTyping = true;
        TypeWriterOpeningText.text = "";
        float delay = 1f / Mathf.Max(1f, charsPerSecond);

        // RichText（<color>など）は一気に出す
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '<')  // リッチテキストタグをスキップ
            {
                int close = line.IndexOf('>', i);
                if (close != -1)
                {
                    TypeWriterOpeningText.text += line.Substring(i, close - i + 1);
                    i = close;
                    continue;
                }
            }

            TypeWriterOpeningText.text += line[i];

            if (tick) tick.PlayOneShot(tick.clip);

            yield return new WaitForSeconds(delay);
        }

        isTyping = false;
    }

    void StopTypingAndShowFull()
    {
        if (typingCo != null) StopCoroutine(typingCo);
        TypeWriterOpeningText.text = currentLine;
        isTyping = false;
    }

    // 例：黒背景をフェードアウトさせたい時に呼ぶ
    public void FadeOutBackground(float duration = 0.6f)
    {
        if (!Image) return;
        StartCoroutine(FadeCo(duration));
    }

    IEnumerator FadeCo(float d)
    {
        float t = 0;
        Color startColor = Image.color;
        float startAlpha = startColor.a;
        while (t < d)
        {
            t += Time.deltaTime;
            Color newColor = Image.color;
            newColor.a = Mathf.Lerp(startAlpha, 0f, t / d);
            Image.color = newColor;
            yield return null;
        }
        Color finalColor = Image.color;
        finalColor.a = 0f;
        Image.color = finalColor;
    }
}
