using System;
using UnityEngine;
using System.Collections.Generic;

public class MenuPresenter : MonoBehaviour
{
    [SerializeField] private TablePresenter _tablePresenter;
    [SerializeField] private MenuCommandView _menuCommandView;
    [SerializeField] private TableScrollSnap _tableScrollSnap;
    [SerializeField] private Transform _parent;
    
    [Header("프리팹")] 
    [SerializeField] private GameObject _categoryPrefab;
    [SerializeField] private GameObject _menuPrefab;
    
    [Header("Window")]
    [SerializeField] private MenuInputWindow _menuInputWindow;
    [SerializeField] private CategoryInputWindow _categoryInputWindow;
    [SerializeField] private DeleteCategoryWindow _deleteCategoryWindow;
    [SerializeField] private MenusNumberInputWindow _menusNumberInputWindow;
    [SerializeField] private MenuDeleteWindow _menuDeleteWindow;
    
    [Header("View")]
    [SerializeField] private CalculationView calculationView;

    [Header("디버깅")] 
    private string curMenuKey;
    [SerializeField] private CalculationTarget calculationTarget;
    [SerializeField] private List<string> allocateList = new List<string>();
    private bool calculationMod = false;

    private CategoryView _targetCategory;
    private MenuView _targetMenu;
    private int _categoryId = 0;
    
    private void Awake()
    {
        _menuCommandView.AddCategoryCallback(CreateCategory);
        _menuCommandView.AddMenuCallback(AddMenu);
        _menuCommandView.ModifyCallback(Modify);
        _menuCommandView.DeleteCallback(Delete);
        calculationView.OnClickCheckCallback(Calculate);
        calculationView.OnClickCancelCallback(OffCalculationMode);
    }

    // 카테고리 생성
    private void CreateCategory()
    {
        var category = Instantiate(_categoryPrefab, _parent);
        _categoryId++;
        
        var view = category.GetComponent<CategoryView>();
        var newName = MakeCategoryName(_categoryId);
        
        view.Setting(newName, Color.yellow);
        view.SelectCategory(GetCategoryTarget);

        MenuManager manager = MenuManager.Instance;
        manager.CreateCategory(newName, view);
    }

    // 카테고리 선택
    private void GetCategoryTarget(CategoryView target)
    {
        // 이미 선택된 카테고리 다시 클릭 → 해제
        if (_targetCategory == target)
        {
            _targetCategory?.SelectDisplay(false);
            _targetCategory = null;
            return;
        }
        
        _targetCategory?.SelectDisplay(false);

        _targetMenu?.SelectDisplay(false);
        _targetMenu = null;

        _targetCategory = target;
        _targetCategory.SelectDisplay(true);
    }

    // 카테고리 기본 이름 생성
    private string MakeCategoryName(int n)
    {
        return $"메뉴 {n}";
    }

    // 현재 선택된 카테고리 이름 가져오기
    private string GetCurrentCategoryName()
    {
        // 카테고리 직접 선택 상태
        if (_targetCategory != null)
            return _targetCategory.Name;

        // 메뉴 선택 상태
        if (_targetMenu != null)
            return _targetMenu.CategoryAffiliation;

        return null;
    }

    // 카테고리 수정 입력
    private void EnterModifyCategoryInfo(CategoryView info)
    {
        _categoryInputWindow.Setting(info.Name);
    }
    
    // 카테고리 삭제
    private void DeleteCategory(CategoryView info)
    {
        if (_targetCategory == null)
        {
            Debug.LogError("삭제 대상 카테고리가 없습니다.");
            return;
        }

        MenuManager manager = MenuManager.Instance;
        var data = manager.GetMenus(info.Name);
        
        if (data.Count > 0)
        {
            _deleteCategoryWindow.Setting();
            
        }
        else
        {
            DeleteCategoryTransition();
        }
    }
    
    // 카테고리 삭제 이행
    public void DeleteCategoryTransition()
    {
        AssignedMenuManager assignedMenuManager = AssignedMenuManager.Instance;
        MenuManager menuManager = MenuManager.Instance;

        var view = _targetCategory;

        if (view == null)
        {
            Debug.LogError("카테고리가 null입니다.");
            return;
        }

        string categoryName = view.Name;

        var menus = menuManager.GetMenus(categoryName);

        if (menus == null || menus.Count == 0)
        {
            //FloatingTextManager.Instance.ShowText("삭제할 메뉴가 없습니다.");
        }
        else
        {
            TableManager tableManager = TableManager.Instance;
            
            foreach (var menu in menus)
            {
                if (menu == null) continue;
                var menuKeys = assignedMenuManager.GetMenuKeys(menu.MenuName);
                var menuData = menuManager.GetMenu(categoryName, menu.MenuName);

                if (menuData == null)
                { ;
                    FloatingTextManager.Instance.ShowText($"메뉴 데이터 없음: {menu.MenuName}");
                    continue;
                }

                string table = "";
                float price = menuData.Price;

                foreach (var menuKey in menuKeys)
                {
                    var members = assignedMenuManager.GetMembers(menuKey);

                    if (members != null)
                    {
                        if (table == "")
                            table = assignedMenuManager.GetTableName(menuKey);
                        
                        foreach (var member in members)
                        {
                            if (member?.Member?.view != null)
                            {
                                var memberPrice = assignedMenuManager.GetMemberPrice(menuKey, member.Member.memberName);
                                member.Member.view.PriceUpdate(memberPrice, false); 
                            }
                        }
                    }

                    foreach (var tableName in menu.View.AllocatedTables)
                    {
                        var tableView = tableManager.GetTableView(tableName);
                            
                        if (tableView != null)
                        {
                            var priceResult =  assignedMenuManager.GetTableTotalPrice(tableView.TableName);
                            tableView.PriceTextUpdata(priceResult);          
                        }
                    }
                    
                    assignedMenuManager.DeleteAssignedMenu(menuKey);
                }
            }
        }

        menuManager.ClearCategory(categoryName);
        menuManager.DeleteCategory(categoryName);

        view.Destroy();
        _targetCategory = null;
    }
    
    // 메뉴 추가
    private void AddMenu()
    {
        string categoryName = GetCurrentCategoryName();

        if (string.IsNullOrEmpty(categoryName))
        {
            FloatingTextManager.Instance.ShowText("카테고리 타겟이 존재하지 않습니다!");
            return;
        }

        EnterCreateMenuInfo(categoryName);
    }

    // 메뉴 생성용 입력창
    private void EnterCreateMenuInfo(string categoryName)
    {
        _menuInputWindow.Setting(categoryName, true);
    }

    // 메뉴 수정용 입력창
    private void EnterModifyMenuInfo(MenuView info)
    {
        _menuInputWindow.Setting(
            info.CategoryAffiliation,
            false,
            info.MenuName,
            info.Price
        );
    }

    // 메뉴 생성
    public void CreateMenu(string categoryName, string menuName, string price)
    {
        var manager = MenuManager.Instance;
        var category = manager.GetCategoryView(categoryName);

        if (category == null)
        {
            Debug.LogError($"CategoryView 없음: {categoryName}");
            return;
        }

        var menu = Instantiate(_menuPrefab, category.GetMenuContainer());
        var view = menu.GetComponent<MenuView>();

        view.Setting(categoryName, menuName, price);
        view.SelectMenu(GetMenuTarget);
        view.SendMenu(EnterMenuNumber);

        view.ColorDetermination(category.OriginalColor);

        manager.CreateMenu(categoryName, menuName, view);

        var menuN = manager.GetMenuCount(categoryName);
        category.ContainerSizeUpdate(menuN);
    }

    // 메뉴 선택
    private void GetMenuTarget(MenuView target)
    {
        // 같은 메뉴 다시 클릭 → 선택 해제
        if (_targetMenu == target)
        {
            _targetMenu?.SelectDisplay(false);
            _targetMenu = null;
            return;
        }

        _targetMenu?.SelectDisplay(false);

        _targetCategory?.SelectDisplay(false);
        _targetCategory = null;

        _targetMenu = target;
        _targetMenu.SelectDisplay(true);
    }

    // 수정하기
    private void Modify()
    {
        if (_targetCategory != null)
        {
            EnterModifyCategoryInfo(_targetCategory);
        }
        else if (_targetMenu != null)
        {
            EnterModifyMenuInfo(_targetMenu);
        }
        else
        {
            FloatingTextManager.Instance.ShowText("선택된 오브젝트가 없습니다.");
        }
    }
    
    // 삭제하기
    private void Delete()
    {
        if (_targetCategory != null)
        {
            DeleteCategory(_targetCategory);
        }
        else if (_targetMenu != null)
        {
            DeleteMenu(_targetMenu);
        }
        else
        {
            FloatingTextManager.Instance.ShowText("선택된 오브젝트가 없습니다.");
        }
    }
    
    // 카테고리 수정
    public void ModifyCategory(string name, Color color)
    {
        if (_targetCategory == null)
        {
            Debug.LogError("수정 대상 카테고리가 없습니다.");
            return;
        }

        var colorChanged = (_targetCategory.OriginalColor != color);
        
        MenuManager manager = MenuManager.Instance;
        manager.RenameCategory(_targetCategory.Name, name);
        
        _targetCategory.Setting(name, color);
            
        if (colorChanged)
        {
            MenuColorChange(color);
        }
    }

    // 메뉴 색 변경
    private void MenuColorChange(Color color)
    {
        MenuManager manager = MenuManager.Instance;
        var info = manager.GetMenus(_targetCategory.Name);

        foreach (var menu in info)
        {
            menu.View.ColorDetermination(color);
        }
    }

    // 메뉴 수정
    public void ModifyMenu(string categoryName, string oidName, string menuName, string price)
    {
        if (_targetMenu == null)
        {
            Debug.LogError("수정 대상 메뉴가 없습니다.");
            return;
        }

        if (!int.TryParse(price, out int parsedPrice))
        {
            Debug.LogError($"가격 변환 실패 : {price}");
            return;
        }

        MenuManager manager = MenuManager.Instance;
        AssignedMenuManager assignedMenuManager = AssignedMenuManager.Instance;
        TableManager tableManager = TableManager.Instance;
        
        // 메뉴 정보 수정
        manager.RenameMenu(categoryName, oidName, menuName, parsedPrice);
        _targetMenu.Setting(categoryName, menuName, price);
        
        // 멤버들 갱신
        foreach (var menuKey in assignedMenuManager.GetMenuKeys(_targetMenu.MenuName))
        {
            var assignedInfos = assignedMenuManager.GetMembers(menuKey);
            
            assignedMenuManager.SetTotalPrice(menuKey, parsedPrice);

            if (assignedInfos == null || assignedInfos.Count == 0)
                continue;

            float totalPrice = parsedPrice;
            int memberCount = assignedInfos.Count;

            // 100원 단위 내림
            float baseUnit = 100f;
            float rawBase = totalPrice / memberCount;
            float basePrice = Mathf.Floor(rawBase / baseUnit) * baseUnit;
            float distributedTotal = basePrice * memberCount;
            float remainder = totalPrice - distributedTotal;

            for (int i = 0; i < assignedInfos.Count; i++)
            {
                float finalPrice = basePrice;

                if (i == 0)
                {
                    finalPrice += remainder;
                }

                float oldPrice = assignedInfos[i].AssignedPrice;
                float newPrice = finalPrice;

                // 기존 가격 제거
                assignedInfos[i].Member.view.PriceUpdate(oldPrice, false);

                // 데이터 갱신
                assignedInfos[i].AssignedPrice = newPrice;

                // 새 가격 추가
                assignedInfos[i].Member.view.PriceUpdate(newPrice, true);
            }
        }
        
        // 테이블 UI들 갱신
        foreach (var tableName in _targetMenu.AllocatedTables)
        {
            var tableView = tableManager.GetTableView(tableName);
                            
            if (tableView != null)
            {
                var priceResult =  assignedMenuManager.GetTableTotalPrice(tableView.TableName);
                tableView.PriceTextUpdata(priceResult);          
            }
        }
    }
    
    // 메뉴 삭제
    public void DeleteMenu(MenuView info)
    {
        if (_targetMenu == null)
        {
            FloatingTextManager.Instance.ShowText("삭제 대상 메뉴가 없습니다.");
            return;
        }

        AssignedMenuManager manager = AssignedMenuManager.Instance;

        var keys = manager.GetMenuKeys(_targetMenu.MenuName);
            
        if (keys.Count == 0)
        {
            DeleteMenuTransition(info.CategoryAffiliation, info.MenuName);
        }
        else
        {
            CheckDeleteMenu(info.CategoryAffiliation, info.MenuName);
        }
    }

    // 메뉴 삭제 이행 여부
    private void CheckDeleteMenu(string categoryName, string menuName)
    {
        _menuDeleteWindow.Setting(categoryName, menuName);
    }
    
    // 메뉴 삭제 이행
    public void DeleteMenuTransition(string categoryName, string menuName)
    {
        MenuManager menuManager = MenuManager.Instance;
        AssignedMenuManager assignedMenuManager = AssignedMenuManager.Instance;
        
        var view = menuManager.GetMenu(categoryName, menuName);
        
        if (view == null)
        {
            Debug.LogError($"메뉴를 찾을 수 없음: {categoryName} / {menuName}");
            return;
        }
        
        TableManager tableManager = TableManager.Instance;
        
        var menuKeys = assignedMenuManager.GetMenuKeys(menuName);
        var price = menuManager.GetMenu(categoryName, menuName).Price;
        string table = "";
        
        foreach (var menuKey in menuKeys)
        {
            var members = assignedMenuManager.GetMembers(menuKey);

            if (table == "")
                table = assignedMenuManager.GetTableName(menuKey);

            foreach (var member in members)
            {
                var memberPrice = assignedMenuManager.GetMemberPrice(menuKey, member.Member.memberName);
                member.Member.view.PriceUpdate(memberPrice, false);
            }
            
            assignedMenuManager.DeleteAssignedMenu(menuKey);
        }

        foreach (var tableName in view.AllocatedTables)
        {
            var tableView = tableManager.GetTableView(tableName);
                            
            if (tableView != null)
            {
                var priceResult =  assignedMenuManager.GetTableTotalPrice(tableView.TableName);
                tableView.PriceTextUpdata(priceResult);          
            }
        }
        
        menuManager.DeleteMenu(categoryName,menuName);
        _targetMenu = null;
        view.Destroy();
        
        var category = menuManager.GetCategoryView(categoryName);
        var menuN = menuManager.GetMenuCount(categoryName);
        category.ContainerSizeUpdate(menuN);
    }
    
    // 메뉴 수량 입력
    private void EnterMenuNumber(MenuView info)
    {
        _menusNumberInputWindow.Setting(info);
    }
    
    // 계산 모드
    public void OnCalculationMode(MenuView info, int n)
    {
        TableManager manager = TableManager.Instance;
        var membersN = manager.GetMemberCount(_tableScrollSnap.CurrentTableName);

        calculationMod = true;
        
        if (membersN == 0)
        {
            FloatingTextManager.Instance.ShowText("해당 테이블의 멤버는 존재하지 않습니다.");
            return;
        }
        
        calculationTarget = new CalculationTarget(
            info.CategoryAffiliation,
            info.MenuName,
            info.Price * n,
            n,
            _tableScrollSnap.CurrentTableName
        );
        
        calculationView.OnButton(true);
        calculationView.OnCover(true);
        calculationView.SettingTable($"{_tableScrollSnap.CurrentTableName} x({n})");
        calculationView.SettingCategory(info.CategoryAffiliation, info.MenuName, info.Price * n);
        _tableScrollSnap.SetLockScroll(true);
        
        var members = manager.GetMembers(_tableScrollSnap.CurrentTableName);
        
        foreach (var member in members)
        {
            member.view.SetAllocationCallback(OnAllocation);
            member.view.OnLock(true);
        }
    }

    // 멤버 할당
    private void OnAllocation(string tableName, string memberName)
    {
        if(!calculationMod) return;
        
        if (allocateList.Contains(memberName))
        {
            allocateList.Remove(memberName);
        }
        else
        {
            allocateList.Add(memberName);
        }
    }
    
    // 계산하기
    private void Calculate()
    {
        /*Debug.Log("=== Calculate Start ===");

        Debug.Log($"calculationTarget : {(calculationTarget == null ? "NULL" : "OK")}");
        Debug.Log($"AssignedMenuManager : {(AssignedMenuManager.Instance == null ? "NULL" : "OK")}");
        Debug.Log($"MenuManager : {(MenuManager.Instance == null ? "NULL" : "OK")}");
        Debug.Log($"TableManager : {(TableManager.Instance == null ? "NULL" : "OK")}");
        Debug.Log($"allocateList : {(allocateList == null ? "NULL" : allocateList.Count.ToString())}");*/
        
        if (calculationTarget == null)
        {
            Debug.LogError("CalculationTarget이 없습니다.");
            return;
        }

        if (allocateList == null || allocateList.Count == 0)
        {
            FloatingTextManager.Instance.ShowText("할당된 멤버가 없습니다.");
            return;
        }

        AssignedMenuManager manager = AssignedMenuManager.Instance;
        MenuManager menuManager = MenuManager.Instance;

        // 메뉴에 할당된 테이블 메모
        var menuView = menuManager.GetMenu(calculationTarget.targetCategory, calculationTarget.targetMenu);
        menuView.UpdateAssignedTable(calculationTarget.targetTable, true);

        // 메뉴 키 생성
        string menuKey = manager.CreateAssignedMenu(calculationTarget.targetMenu, calculationTarget.targetTable, calculationTarget.targetNumber);
        curMenuKey = menuKey;

        float totalPrice = calculationTarget.targetPrice;
        int memberCount = allocateList.Count;

        if (memberCount == 0)
            return;

        // ✅ 100원 단위 내림
        float baseUnit = 100f;
        float rawBase = totalPrice / memberCount;
        float basePrice = Mathf.Floor(rawBase / baseUnit) * baseUnit;
        float distributedTotal = basePrice * memberCount;
        float remainder = totalPrice - distributedTotal;

        // 멤버 할당
        for (int i = 0; i < allocateList.Count; i++)
        {
            string memberName = allocateList[i];

            float finalPrice = basePrice;

            // 첫 번째 멤버가 나머지 부담
            if (i == 0)
            {
                finalPrice += remainder;
            }

            var members = TableManager.Instance.GetMembers(calculationTarget.targetTable);
            MemberData member = members.Find(m => m.memberName == memberName);

            if (member == null)
            {
                Debug.LogWarning($"멤버를 찾을 수 없음: {memberName}");
                continue;
            }
            
            manager.AddMember(menuKey, member, finalPrice);
        }

        ReturnUICalculationResults();
        OffCalculationMode();
    }
    
    // 계산 결과 UI에 반환
    private void ReturnUICalculationResults()
    {
        TableManager tableManager = TableManager.Instance;
        AssignedMenuManager assignedMenuManager = AssignedMenuManager.Instance;

        var table = tableManager.GetTableData(calculationTarget.targetTable).view;
        
        if (table != null)
        {
            var priceResult =  assignedMenuManager.GetTableTotalPrice(table.TableName);
            table.PriceTextUpdata(priceResult);          
        }

        foreach (var memberName in allocateList)
        {
            var member = tableManager.GetMemberView(calculationTarget.targetTable, memberName);
            var price = assignedMenuManager.GetMemberPrice(curMenuKey, memberName);

            member.PriceUpdate(price, true);
            member.UpdateAssignedKey(curMenuKey,true);
        }
    }
    
    // 계산 모드 종료
    private void OffCalculationMode()
    {
        calculationMod = false;
        calculationView.OnButton(false);
        calculationView.OnCover(false);
        calculationView.OnDate(false);
        
        _tableScrollSnap.SetLockScroll(false);
        curMenuKey = null;
        allocateList.Clear();
        
        var members = TableManager.Instance.GetMembers(_tableScrollSnap.CurrentTableName);
        
        foreach (var member in members)
        {
            member.view.OnLock(false);
            member.view.RestoreColor();
        }
    }
}

[Serializable]
public class CalculationTarget
{
    public string targetCategory;
    public string targetMenu;
    public float targetPrice;
    public int targetNumber;
    
    public string targetTable;
    
    public CalculationTarget(string category, string menu, float price, int number,  string table)
    {
        targetCategory = category;
        targetMenu = menu;
        targetPrice = price;
        targetNumber = number;
        targetTable = table;
    }

    public void Clear()
    {
        targetCategory = null;
        targetMenu = null;
        targetPrice = 0;
        targetNumber = 0;
        targetTable = null;
    }
}