using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TableScrollSnap : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform content;

    [Header("Snap")]
    [SerializeField] private float snapSpeed = 10f;
    [SerializeField] private float tableWidth = 1080f;

    [Tooltip("다음 페이지로 넘어가기 위한 비율")]
    [Range(0f, 1f)]
    [SerializeField] private float snapThreshold = 0.3f;

    [Header("Velocity")]
    [SerializeField] private float stopVelocity = 200f;

    // 현재 선택된 테이블 View
    private TableView _currentTableView;

    /// <summary>
    /// 현재 선택된 테이블 이름
    /// </summary>
    public string CurrentTableName =>
        _currentTableView == null
            ? string.Empty
            : _currentTableView.TableName;

    /// <summary>
    /// 현재 선택된 테이블 View
    /// </summary>
    public TableView CurrentTableView => _currentTableView;

    private bool _isDragging;
    private bool _waitForSnap;
    private bool _isSnapping;

    private bool _lockScroll;

    private Vector2 _targetPosition;

    private void Start()
    {
        ApplyLockState();

        // 시작 시 첫 번째 테이블 저장
        UpdateCurrentTable(0);
    }

    private void Update()
    {
        // 드래그 후 관성 멈출 때까지 대기
        if (_waitForSnap)
        {
            float velocity = Mathf.Abs(scrollRect.velocity.x);

            if (velocity <= stopVelocity)
            {
                _waitForSnap = false;

                SnapToNearest();
            }
        }

        // 스냅 처리
        if (_isSnapping)
        {
            content.anchoredPosition = Vector2.Lerp(
                content.anchoredPosition,
                _targetPosition,
                Time.deltaTime * snapSpeed
            );

            if (Vector2.Distance(
                    content.anchoredPosition,
                    _targetPosition) < 1f)
            {
                content.anchoredPosition = _targetPosition;

                scrollRect.velocity = Vector2.zero;

                _isSnapping = false;

                Debug.Log($"스냅 완료 : {CurrentTableName}");
            }
        }

        // 삭제 대응
        if (_currentTableView == null &&
            content.childCount > 0)
        {
            UpdateCurrentTable(0);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_lockScroll)
            return;

        _isDragging = true;

        _waitForSnap = false;

        _isSnapping = false;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (_lockScroll)
            return;

        _isDragging = false;

        _waitForSnap = true;
    }

    /// <summary>
    /// 가장 가까운 테이블로 스냅
    /// </summary>
    public void SnapToNearest()
    {
        if (content.childCount <= 0)
        {
            _currentTableView = null;
            return;
        }

        float currentX = -content.anchoredPosition.x;

        int baseIndex = Mathf.FloorToInt(
            currentX / tableWidth);

        float offset = currentX % tableWidth;

        float ratio = offset / tableWidth;

        int targetIndex = baseIndex;

        if (ratio >= snapThreshold)
        {
            targetIndex++;
        }

        // 범위 제한
        targetIndex = Mathf.Clamp(
            targetIndex,
            0,
            content.childCount - 1
        );

        float targetX = -(targetIndex * tableWidth);

        _targetPosition = new Vector2(
            targetX,
            content.anchoredPosition.y
        );

        // 현재 테이블 갱신
        UpdateCurrentTable(targetIndex);

        _isSnapping = true;
    }

    /// <summary>
    /// 현재 선택된 테이블 갱신
    /// </summary>
    public void UpdateCurrentTable(int index)
    {
        if (index < 0 ||
            index >= content.childCount)
        {
            _currentTableView = null;
            return;
        }

        Transform target = content.GetChild(index);

        TableView tableView =
            target.GetComponent<TableView>();

        if (tableView == null)
        {
            Debug.LogWarning("TableView 없음");

            _currentTableView = null;

            return;
        }

        _currentTableView = tableView;
    }

    /// <summary>
    /// 현재 테이블 강제 새로고침
    /// </summary>
    public void RefreshCurrentTable()
    {
        if (content.childCount <= 0)
        {
            _currentTableView = null;
            return;
        }

        SnapToNearest();
    }

    /// <summary>
    /// 스크롤 잠금 설정
    /// </summary>
    public void SetLockScroll(bool isLocked)
    {
        _lockScroll = isLocked;

        ApplyLockState();
    }

    /// <summary>
    /// 잠금 상태 적용
    /// </summary>
    private void ApplyLockState()
    {
        if (scrollRect == null)
            return;

        scrollRect.horizontal = !_lockScroll;

        scrollRect.velocity = Vector2.zero;
    }
}