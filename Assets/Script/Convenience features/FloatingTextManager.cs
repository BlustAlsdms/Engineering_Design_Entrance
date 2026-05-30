using System.Collections;
using TMPro;
using UnityEngine;

public class FloatingTextManager : Singleton<FloatingTextManager>
{
    [SerializeField] private TextMeshProUGUI textObject;

    [Header("Animation")]
    [SerializeField] private float moveDistance = 50f;
    [SerializeField] private float lifeTime = 1.5f;

    private Coroutine currentRoutine;
    private Vector3 initialPosition;

    private void Awake()
    {
        initialPosition = textObject.rectTransform.localPosition;
        textObject.gameObject.SetActive(false);
    }

    public void ShowText(string message)
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);

            // 이전 애니메이션 상태 복구
            textObject.rectTransform.localPosition = initialPosition;

            Color resetColor = textObject.color;
            resetColor.a = 1f;
            textObject.color = resetColor;
        }

        textObject.text = message;
        currentRoutine = StartCoroutine(FloatingRoutine());
    }

    private IEnumerator FloatingRoutine()
    {
        textObject.gameObject.SetActive(true);

        RectTransform rect = textObject.rectTransform;

        rect.localPosition = initialPosition;

        Color color = textObject.color;
        color.a = 1f;
        textObject.color = color;

        float elapsed = 0f;

        while (elapsed < lifeTime)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / lifeTime;

            // 시작 위치 기준으로 이동
            rect.localPosition =
                initialPosition + Vector3.up * (moveDistance * t);

            // 페이드 아웃
            color.a = Mathf.Lerp(1f, 0f, t);
            textObject.color = color;

            yield return null;
        }

        // 원상복구
        rect.localPosition = initialPosition;

        color.a = 1f;
        textObject.color = color;

        textObject.gameObject.SetActive(false);
        currentRoutine = null;
    }
}