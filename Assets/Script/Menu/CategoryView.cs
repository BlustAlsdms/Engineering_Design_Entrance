using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CategoryView : MonoBehaviour
{
    [Header("디버깅")]
    [SerializeField] private string _name = "";
    
    [Header("UI")]
    [SerializeField] private GameObject _categoryView;
    [SerializeField] private Transform _menuContainer;
    [SerializeField] private TMP_Text _nameText;

    private RectTransform _rect;
    private LongPressButton _button;
    private Image _image;
    private Image _categoryImage;
    private Color _originalColor;
    private bool _select;

    private const float BaseHeight = 160f;
    private const float ExtensionHeight = 80f;
    
    private Action<CategoryView> _onClickSelectCategory;

    public string Name => _name;
    public Color OriginalColor => _originalColor;
    
    // 콜백 전달
    public void SelectCategory(Action<CategoryView> callback) =>  _onClickSelectCategory = callback;
        
    private void Awake()
    {
        _rect =  GetComponent<RectTransform>();
        _button = _categoryView.GetComponent<LongPressButton>();
        _image = GetComponent<Image>();
        _categoryImage = _categoryView.GetComponent<Image>();
        _originalColor = _image.color;
    }
    
    private void Start()
    {
        _button.onClick += SelectCategory;
    }
    
    // 세팅
    public void Setting(string rename, Color color)
    {
        _name = rename;
        _nameText.text = _name;
        _originalColor = color;

        ApplyColor(color);
    }
    
    // 색 적용
    private void ApplyColor(Color color)
    {
        if (!_select)
        {
            _categoryImage.color = color;
        }
        else
        {
            _categoryImage.color = new Color(
                1f - color.r,
                1f - color.g,
                1f - color.b,
                color.a
            );
        }
       
        _image.color = Darken(color, 0.5f);
    }

    public Transform GetMenuContainer() =>  _menuContainer;

    // 카테고리 선택 (자신)
    private void SelectCategory()
    {
        _onClickSelectCategory?.Invoke(this);
    }
    
    // 카테고리 선택 표시
    public void SelectDisplay(bool whether)
    {
        _select =  whether;
        if (whether)
        {
            // 색 반전
            Color color = _originalColor;

            _categoryImage.color = new Color(
                1f - color.r,
                1f - color.g,
                1f - color.b,
                color.a
            );
        }
        else
        {
            // 원래 색 복구
            _categoryImage.color = _originalColor;
        }
    }
    
    // 컨테이너 크기 업데이트 (메뉴 비례)
    public void ContainerSizeUpdate(int menuN)
    {
        int child = menuN;
        Debug.Log($"현재 카테고리의 메뉴 수 : {child}");

        int itemsPerRow = 2;
        float rowHeight = ExtensionHeight;

        int rows = Mathf.CeilToInt(child / (float)itemsPerRow);

        Vector2 size = _rect.sizeDelta;

        size.y = BaseHeight + Mathf.Max(0, rows - 1) * rowHeight;

        _rect.sizeDelta = size;
    }
    
    private Color Darken(Color c, float amount)
    {
        // amount = 0~1 (1에 가까울수록 더 어두워짐)
        return Color.Lerp(c, Color.black, amount);
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }
}