using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LongPressButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Long Press")]
    [SerializeField] private float holdTime = 1f;

    [Header("Visual")]
    [SerializeField] private Image targetImage;

    [Tooltip("0 = 검정, 1 = 원래색")]
    [Range(0f, 1f)]
    [SerializeField] private float darkenAmount = 0.3f;

    private float pressStartTime;
    private bool isHolding;

    private Color originalColor;
    private Color targetDarkColor;

    public Action onLongPress;
    public Action onClick;

    private void Awake()
    {
        if (targetImage == null)
            targetImage = GetComponent<Image>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (targetImage == null)
            return;

        isHolding = true;
        pressStartTime = Time.time;

        // 롱프레스 이벤트가 있을 때만 색상 애니메이션 준비
        if (onLongPress != null)
        {
            originalColor = targetImage.color;

            targetDarkColor = new Color(
                originalColor.r * darkenAmount,
                originalColor.g * darkenAmount,
                originalColor.b * darkenAmount,
                originalColor.a
            );
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isHolding)
        {
            if (onLongPress != null)
                RestoreColor();

            return;
        }

        isHolding = false;

        if (onLongPress != null)
            RestoreColor();

        float duration = Time.time - pressStartTime;

        if (duration >= holdTime)
        {
            onLongPress?.Invoke();
        }
        else
        {
            onClick?.Invoke();
        }
    }

    private void Update()
    {
        if (!isHolding || targetImage == null)
            return;

        float duration = Time.time - pressStartTime;

        // 롱프레스 이벤트가 있을 때만 색상 변화
        if (onLongPress != null)
        {
            float progress = Mathf.Clamp01(duration / holdTime);

            targetImage.color = Color.Lerp(
                originalColor,
                targetDarkColor,
                progress
            );
        }

        if (duration >= holdTime)
        {
            isHolding = false;

            if (onLongPress != null)
            {
                RestoreColor();
                onLongPress.Invoke();
            }
        }
    }

    private void RestoreColor()
    {
        if (targetImage == null)
            return;

        targetImage.color = originalColor;
    }

    private void OnDisable()
    {
        RestoreColor();
        isHolding = false;
    }
}