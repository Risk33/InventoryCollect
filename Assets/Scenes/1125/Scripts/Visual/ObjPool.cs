using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

public class TextPool : MonoBehaviour
{
    [SerializeField] RectTransform container;
    [SerializeField] TextMeshProUGUI linePrefab;
    [SerializeField] float lineHeight = 40f;
    [SerializeField] float lifeTime = 2f;     // 이 시간이 지나면 페이드아웃 시작
    [SerializeField] float moveSpeed = 12f;   // 클수록 빨리 따라감
    [SerializeField] float fadeSpeed = 5f;    // 초당 알파 변화량
    [SerializeField] int prewarmCount = 10;    // 미리 만들어 둘 개수

    class Line
    {
        public TextMeshProUGUI text;
        public RectTransform rt;
        public CanvasGroup cg;
        public float age;
    }

    readonly List<Line> lines = new();   // index 0 = 가장 오래된 줄
    ObjectPool<Line> pool;

    void Awake()
    {
        pool = new ObjectPool<Line>(
            createFunc: CreateLine,
            actionOnGet: l => l.rt.gameObject.SetActive(true),
            actionOnRelease: l => l.rt.gameObject.SetActive(false),
            actionOnDestroy: l => Destroy(l.rt.gameObject),
            collectionCheck: false,
            defaultCapacity: prewarmCount,
            maxSize: 32);

        // 프리웜: 첫 로그가 뜰 때 Instantiate 비용이 생기지 않도록 미리 생성
        var temp = new List<Line>();
        for (int i = 0; i < prewarmCount; i++) temp.Add(pool.Get());
        foreach (Line l in temp) pool.Release(l);
    }

    Line CreateLine()
    {
        TextMeshProUGUI text = Instantiate(linePrefab, container);
        if (!text.TryGetComponent(out CanvasGroup cg))
            cg = text.gameObject.AddComponent<CanvasGroup>();

        text.gameObject.SetActive(false);
        return new Line { text = text, rt = text.rectTransform, cg = cg };
    }

    public void Push(string message)
    {
        Line line = pool.Get();

        // 재사용 오브젝트라서 상태를 전부 초기화
        line.text.text = message;
        line.age = 0f;
        line.cg.alpha = 0f;
        line.rt.anchoredPosition = new Vector2(0f, -lineHeight); // 한 칸 아래에서 등장
        line.rt.SetAsLastSibling();                              // 최신 줄이 위에 그려지도록

        lines.Add(line);
    }

    public void ClearAll()
    {
        foreach (Line l in lines) pool.Release(l);
        lines.Clear();
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        float t = 1f - Mathf.Exp(-moveSpeed * dt);

        for (int i = lines.Count - 1; i >= 0; i--)   // 최신 → 오래된 순
        {
            Line line = lines[i];
            int slot = lines.Count - 1 - i;          // 최신 = 0번 칸

            // 위치
            Vector2 pos = line.rt.anchoredPosition;
            pos.y = Mathf.Lerp(pos.y, slot * lineHeight, t);
            line.rt.anchoredPosition = pos;

            // 수명 → 페이드
            line.age += dt;
            bool expired = line.age >= lifeTime;
            line.cg.alpha = Mathf.MoveTowards(line.cg.alpha, expired ? 0f : 1f, fadeSpeed * dt);

            // 완전히 사라지면 풀에 반납
            if (expired && line.cg.alpha <= 0f)
            {
                pool.Release(line);
                lines.RemoveAt(i);
            }
        }
    }
}
