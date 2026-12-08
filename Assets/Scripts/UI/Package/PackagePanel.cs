using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public enum PackageMode
{
    normal,
    delete,
    sort,
}

public enum CurrentPanel
{
    Weapon,
    Food,
}


public class PackagePanel : BasePanel
{
    public Transform UIMenu;
    public Transform UIMenuWeapon;
    public Transform UIMenuFood;
    public Transform UITabName;
    public Transform UINumText;
    public Transform UICoinNumText;
    public Transform UICloseBtn;
    public Transform UICenter;
    public Transform UIScrollView;
    public Transform UIDetailPanel;
    public Transform UILeftBtn;
    public Transform UIRightBtn;
    public Transform UIDeletePanel;
    public Transform UIDeleteBackBtn;
    public Transform UIDeleteInfoText;
    public Transform UIDeleteBackConfirmBtn;
    public Transform UIBottomMenus;
    public Transform UIFoodUsingBtn;
    public Transform UIWeaponUsingBtn;
    public Transform UIDeleteBtn;
    public Transform UIDetailBtn;



    public GameObject PackageUIItemPrefab;

    public GameObject PackageUIFoodItemPrefab;

    public GameObject PackageUIWeaponPrefab;

    //当前处于什么模式
    public PackageMode curMode = PackageMode.normal;

    //当前处于什么界面
    public CurrentPanel curPanel = CurrentPanel.Weapon;

    public List<string> deleteChooseUid;

    private string _chooseWeaponUid;
    private string _chooseFoodUid;
    public string chooseWeaponUID
    {
        get
        {
            return _chooseWeaponUid;
        }
        set
        {
            _chooseWeaponUid = value;
            RefreshDetail();
        }

    }

    public string chooseFoodUID
    {
        get
        {
            return _chooseFoodUid;
        }
        set
        {
            _chooseFoodUid = value;
            RefreshDetail();
        }

    }

    int num;

    //添加删除选中项
    public void AddChooseDeleteUid(string uid)
    {
        this.deleteChooseUid ??= new List<string>();
        if (!this.deleteChooseUid.Contains(uid))
        {
            this.deleteChooseUid.Add(uid);
        }
        else
        {
            this.deleteChooseUid.Remove(uid);
        }
        RefreshDeletePanel();
    }

    private void RefreshDeletePanel()
    {

        RectTransform scrollContent = UIScrollView.GetComponent<ScrollRect>().content;

        switch (curPanel)
        {
            case CurrentPanel.Weapon:
                {
                    foreach (Transform cell in scrollContent)
                    {
                        PackageWeaponCell packageCell = cell.GetComponent<PackageWeaponCell>();

                        packageCell.RefeshDeleteState();
                    }
                }
                break;

            case CurrentPanel.Food:
                {
                    foreach (Transform cell in scrollContent)
                    {
                        PackageFoodCell packageCell = cell.GetComponent<PackageFoodCell>();

                        packageCell.RefeshDeleteState();
                    }
                }
                break;
        }

    }


    override protected void Awake()
    {
        base.Awake();

        InitUI();
    }


    private void OnEnable()
    {
        RefreshUI();
        RefreshCoinUI();

        InitSelectFirstWeapon();

    }

    

    private void InitUI()
    {
        InitUIName();

        InitClick();

        curPanel = CurrentPanel.Weapon;

    }

    private void RefreshUI()
    {
        RefreshScroll();
    }

    private void RefreshCoinUI()
    {
        UICoinNumText.GetComponent<Text>().text = PlayerCurrency.Instance.gold.ToString();
    }

    private void RefreshDetail()
    {


        switch (curPanel)
        {

            case CurrentPanel.Weapon:
                {
                    //找到uid对应的动态数据
                    PackageLocalWeaponItem localItem = GameManager.Instance.GetPackageLocalItemByUID(chooseWeaponUID);

                    ShowDetailPanelByIndex(1);

                    //刷新详情界面
                    UIDetailPanel.GetChild(1).GetComponent<PackageWeaponDetail>().RefreshWeapon(localItem, this);

                }
                break;
            case CurrentPanel.Food:
                {
                    //找到uid对应的动态数据
                    PackageLocalFoodItem localFoodItem = GameManager.Instance.GetPackageLocalFoodItemByUID(chooseFoodUID);

                    ShowDetailPanelByIndex(0);

                    //刷新详情界面
                    UIDetailPanel.GetChild(0).GetComponent<PackageFoodDetail>().RefreshFood(localFoodItem, this);
                }
                break;
        }

    }


    private void RefreshScroll()
    {

        //清理滚动容器中原本的物体
        RectTransform scrollContent = UIScrollView.GetComponent<ScrollRect>().content;

        for (int i = 0; i < scrollContent.childCount; i++)
        {
            Destroy(scrollContent.GetChild(i).gameObject);
        }


        switch (curPanel)
        {
            case CurrentPanel.Weapon:
                {
                    string equipWeaponUid = null;
                    if (PlayerWeaponHandler.Instance != null)
                    {
                        equipWeaponUid = PlayerWeaponHandler.Instance.GetCurrentEquipWeaponUID();
                    }


                    foreach (PackageLocalWeaponItem localData in GameManager.Instance.GetSortPackageLocalWeaponData())
                    {

                        Transform PackageUIItem = Instantiate(PackageUIItemPrefab.transform, scrollContent) as Transform;

                        PackageWeaponCell packageWeaponCell = PackageUIItem.GetComponent<PackageWeaponCell>();

                        packageWeaponCell.Refresh(localData, this);

                        packageWeaponCell.Refresh(localData, this, equipWeaponUid);

                        UIFoodUsingBtn.gameObject.SetActive(false);

                        UIWeaponUsingBtn.gameObject.SetActive(true);
                    }
                }
                break;

            case CurrentPanel.Food:
                {
                    foreach (PackageLocalFoodItem localData in GameManager.Instance.GetSortPackageLocalFoodData())
                    {

                        Transform PackageUIFoodItem = Instantiate(PackageUIFoodItemPrefab.transform, scrollContent) as Transform;

                        PackageFoodCell packageFoodCell = PackageUIFoodItem.GetComponent<PackageFoodCell>();

                        packageFoodCell.Refresh(localData, this);

                        UIWeaponUsingBtn.gameObject.SetActive(false);

                        UIFoodUsingBtn.gameObject.SetActive(true);
                    }
                }
                break;
        }
    }

    private void ShowDetailPanelByIndex(int targetIndex)
    {
        // 空值校验：避免UIDetailPanel未赋值导致报错
        if (UIDetailPanel == null)
        {
            Debug.LogError("UIDetailPanel 未赋值！");
            return;
        }

        // 遍历所有子面板，统一隐藏
        for (int i = 0; i < UIDetailPanel.childCount; i++)
        {
            UIDetailPanel.GetChild(i).gameObject.SetActive(false);
        }

        // 校验目标索引是否合法，避免越界
        if (targetIndex < 0 || targetIndex >= UIDetailPanel.childCount)
        {
            Debug.LogError($"详情面板索引 {targetIndex} 越界！当前UIDetailPanel子物体数量：{UIDetailPanel.childCount}");
            return;
        }

        // 激活目标索引的面板
        UIDetailPanel.GetChild(targetIndex).gameObject.SetActive(true);
    }


    private void InitUIName()
    {
        UIMenu = transform.Find("TopCenter/Menus");
        UIMenuWeapon = transform.Find("TopCenter/Menus/Weapon");
        UIMenuFood = transform.Find("TopCenter/Menus/Food");
        UITabName = transform.Find("LeftTop/TabName");
        UINumText = transform.Find("RightTop/NumText");
        UICoinNumText = transform.Find("RightTop/Coin/CoinNumText");
        UICloseBtn = transform.Find("RightTop/Close");
        UICenter = transform.Find("Center");
        UIScrollView = transform.Find("Center/Scroll View");
        UIDetailPanel = transform.Find("Center/DetailPanel");
        UILeftBtn = transform.Find("Center/TurnLeft");
        UIRightBtn = transform.Find("Center/TurnRight");

        UIDeletePanel = transform.Find("Bottom/DeletePanel");
        UIDeleteBackBtn = transform.Find("Bottom/DeletePanel/Back");
        UIDeleteInfoText = transform.Find("Bottom/DeletePanel/InfoText");
        UIDeleteBackConfirmBtn = transform.Find("Bottom/DeletePanel/ConfirmBtn");
        UIBottomMenus = transform.Find("Bottom/BottomMenus");
        UIFoodUsingBtn = transform.Find("Bottom/BottomMenus/FoodUsingBtn");
        UIWeaponUsingBtn = transform.Find("Bottom/BottomMenus/WeaponUsingBtn");
        UIDeleteBtn = transform.Find("Bottom/BottomMenus/DeleteBtn");
        UIDetailBtn = transform.Find("Bottom/BottomMenus/DetailBtn");

        UIDeletePanel.gameObject.SetActive(false);
        UIBottomMenus.gameObject.SetActive(true);
    }

    private void InitClick()
    {
        UIMenuWeapon.GetComponent<Button>().onClick.AddListener(OnClickWeapon);
        UIMenuFood.GetComponent<Button>().onClick.AddListener(OnClickFood);
        UICloseBtn.GetComponent<Button>().onClick.AddListener(OnClickClose);
        UILeftBtn.GetComponent<Button>().onClick.AddListener(OnClickLeft);
        UIRightBtn.GetComponent<Button>().onClick.AddListener(OnClickRight);

        UIDeleteBackBtn.GetComponent<Button>().onClick.AddListener(OnDeleteBack);
        UIDeleteBackConfirmBtn.GetComponent<Button>().onClick.AddListener(OnDeleteConfirm);
        UIDeleteBtn.GetComponent<Button>().onClick.AddListener(OnDelete);
        UIDetailBtn.GetComponent<Button>().onClick.AddListener(OnDetail);

        UIFoodUsingBtn.GetComponent<Button>().onClick.AddListener(OnFoodUsing);
        UIWeaponUsingBtn.GetComponent<Button>().onClick.AddListener(OnWeaponUsing);

    }

    private void OnFoodUsing()
    {
        print(">>>>> OnFoodUsing");

        // 检查是否有选中的食物
        if (string.IsNullOrEmpty(chooseFoodUID))
        {
            Debug.LogWarning("没有选中的食物");
            return;
        }

        // 获取选中的食物数据
        PackageLocalFoodItem localFoodItem = GameManager.Instance.GetPackageLocalFoodItemByUID(chooseFoodUID);
        if (localFoodItem == null)
        {
            Debug.LogWarning("找不到选中的食物数据");
            return;
        }

        // 获取食物配置表数据
        PackageTableFoodItem foodData = GameManager.Instance.GetPackageFoodItemById(localFoodItem.id);
        if (foodData == null)
        {
            Debug.LogWarning("找不到食物配置数据");
            return;
        }

        // 触发食物使用事件
        FoodEventManager.UseFood(localFoodItem, foodData);

        // 使用后减少食物数量
        localFoodItem.number--;

        // 获取当前所有食物列表
        List<PackageLocalFoodItem> currentFoodList = GameManager.Instance.GetSortPackageLocalFoodData();

        // 如果数量为0，删除该食物
        if (localFoodItem.number <= 0)
        {
            GameManager.Instance.DeletePackageItems(new List<string> { chooseFoodUID }, curPanel);

            // 重新获取删除后的食物列表
            currentFoodList = GameManager.Instance.GetSortPackageLocalFoodData();

            // 自动选中下一个食物
            if (currentFoodList.Count > 0)
            {
                // 选中第一个食物（或者可以选索引相同的，如果存在的话）
                chooseFoodUID = currentFoodList[0].uid;
            }
            else
            {
                // 没有食物了，清空选中
                chooseFoodUID = null;

                UIDetailPanel.GetChild(0).gameObject.SetActive(false);

                var foodDetail = UIDetailPanel.GetChild(0).GetComponent<PackageFoodDetail>();
                if (foodDetail != null)
                {
                    foodDetail.RefreshFood(null, this);
                }
            }
        }
        else
        {
            // 保存数据
            PackageLocalFoodData.Instance.SaveFoodPackage();
        }

        // 刷新UI
        RefreshScroll();

         //如果有选中的食物，刷新详情；否则清空详情
        if (!string.IsNullOrEmpty(chooseFoodUID))
        {
            RefreshDetail();
        }
    }

    public void EquipWeapon(string uid)
    {
        if (string.IsNullOrEmpty(uid))
        {
            Debug.LogWarning("没有选中的武器");
            return;
        }

        PackageLocalWeaponItem localItem = GameManager.Instance.GetPackageLocalItemByUID(uid);
        if (localItem == null)
        {
            Debug.LogWarning("找不到选中的武器数据");
            return;
        }

        PackageTableItem weaponData = GameManager.Instance.GetPackageWeaponItemById(localItem.id);
        if (weaponData == null)
        {
            Debug.LogWarning("找不到武器配置数据");
            return;
        }

        // 调用玩家武器管理器装备武器
        if (PlayerWeaponHandler.Instance != null)
            {
                PlayerWeaponHandler.Instance.EquipWeapon(localItem, weaponData);

            // 可选：显示装备成功的提示
            Debug.Log($"装备武器成功: {weaponData.name}");

            if (curPanel == CurrentPanel.Weapon)
            {
                RefreshScroll();
            }
        }
        else
        {
            Debug.LogError("找不到 PlayerWeaponHandler，请确保角色身上挂载了该脚本");
        }
    }

    private void OnWeaponUsing()
    {
        print(">>>>> OnWeaponUsing");

        EquipWeapon(chooseWeaponUID);
    }

    private void OnClickWeapon()
    {
        print(">>>>> OnClickWeapon");

        curPanel = CurrentPanel.Weapon;
        SwitchTabUIState(curPanel);
        RefreshScroll();
        ShowDetailPanelByIndex(1);
        
    }

    private void OnClickFood()
    {
        print(">>>>> OnClickFood");

        curPanel = CurrentPanel.Food;

        SwitchTabUIState(curPanel);

        RefreshScroll();

        // 获取食物列表
        List<PackageLocalFoodItem> foodList = GameManager.Instance.GetSortPackageLocalFoodData();
        // 自动选中第一个食物
        if (foodList != null && foodList.Count > 0)
        {
            if (chooseFoodUID == null)
            chooseFoodUID = foodList[0].uid;
            else
            RefreshDetail();
        }
        else
        {
            // 没有食物时的处理
            chooseFoodUID = null;
            UIDetailPanel.GetChild(0).gameObject.SetActive(false);
        }
    }

    private void OnClickClose()
    {
        print(">>>>> OnClickClose");
        ClosePanel();
    }
       

    private void OnClickLeft()
    {
        print(">>>>> OnClickLeft");

        

        switch (curPanel)
        {
            case CurrentPanel.Weapon:
                return;
               
            case CurrentPanel.Food:
                {
                    curPanel = CurrentPanel.Weapon;

                    SwitchTabUIState(curPanel);

                    RefreshScroll();

                    ShowDetailPanelByIndex(1);
                }
                break;
        }
    }

    private void OnClickRight()
    {
        print(">>>>> OnClickRight");
      

        switch (curPanel)
        {
            case CurrentPanel.Weapon:
                { 
                   
                    curPanel = CurrentPanel.Food;

                    SwitchTabUIState(curPanel);

                    RefreshScroll();

                    // 获取食物列表
                    List<PackageLocalFoodItem> foodList = GameManager.Instance.GetSortPackageLocalFoodData();
                    // 自动选中第一个食物
                    if (foodList != null && foodList.Count > 0)
                    {
                        if (chooseFoodUID == null)
                            chooseFoodUID = foodList[0].uid;
                        else
                            RefreshDetail();
                    }
                    else
                    {
                        // 没有食物时的处理
                        chooseFoodUID = null;
                        UIDetailPanel.GetChild(0).gameObject.SetActive(false);
                    }

                }
                break;
            case CurrentPanel.Food:
                return;
                
        }
    }

    private void OnDeleteBack()
    {
        print(">>>>> OnDeleteBack");

        curMode = PackageMode.normal;

        UIDeletePanel.gameObject.SetActive(false);
        //重置选中的删除列表
        deleteChooseUid = new List<string>();
        //刷新选中状态
        RefreshDeletePanel();
    }

    private void OnDeleteConfirm()
    {
        print(">>>>> OnDeleteConfirm");

        if(this.deleteChooseUid == null)
        {
            return;
        }
        if(this.deleteChooseUid.Count == 0)
        {
            return;
        }

        GameManager.Instance.DeletePackageItems(this.deleteChooseUid,this.curPanel);
        //删除完后刷新整个背包页面
        RefreshUI();

        switch (curPanel)
        {
            case CurrentPanel.Weapon:
                {
                    List<PackageLocalWeaponItem> weaponList = GameManager.Instance.GetPackageLocalWeaponData();
                    if (weaponList != null && weaponList.Count > 0)
                    {
                        // 有武器时显示第一个
                        UIDetailPanel.GetChild(1).GetComponent<PackageWeaponDetail>().RefreshWeapon(weaponList[0], this);
                    }
                    else
                    {
                        // 没有武器时清空详情或显示空状态
                        ShowDetailPanelByIndex(1);
                        UIDetailPanel.GetChild(1).GetComponent<PackageWeaponDetail>().RefreshWeapon(null, this);
                        // 清空选中
                        chooseWeaponUID = null;
                    }
                }
                break;
            case CurrentPanel.Food:
                {
                    List<PackageLocalFoodItem> foodList = GameManager.Instance.GetPackageLocalFoodData();
                    if (foodList != null && foodList.Count > 0)
                    {
                        // 有食物时显示第一个
                        UIDetailPanel.GetChild(0).GetComponent<PackageFoodDetail>().RefreshFood(foodList[0], this);
                    }
                    else
                    {
                        // 清空选中
                        chooseFoodUID = null;
                        //没有食物时清空详情或显示空状态
                        UIDetailPanel.GetChild(0).gameObject.SetActive(false);
                    }
                break;
        }
        
    }

        
    }

    private void OnDelete()
    {
        print(">>>>> OnDelete");

        curMode = PackageMode.delete;

        UIDeletePanel.gameObject.SetActive(true);
    }

    private void OnDetail()
    {
        print(">>>>> OnDetail");
    }

    /// <summary>
    /// 批量设置Transform的多个子物体激活状态
    /// </summary>
    /// <param name="parentTrans">父物体Transform</param>
    /// <param name="childIndexes">需要设置的子物体索引数组</param>
    /// <param name="isActive">是否激活</param>
    private void SetChildObjectsActive(Transform parentTrans, int[] childIndexes, bool isActive)
    {
        if (parentTrans == null)
        {
            Debug.LogError($"父物体Transform为null，无法设置子物体状态！");
            return;
        }

        foreach (int index in childIndexes)
        {
            if (index >= 0 && index < parentTrans.childCount)
            {
                parentTrans.GetChild(index).gameObject.SetActive(isActive);
            }
            else
            {
                Debug.LogWarning($"父物体{parentTrans.name}不存在索引为{index}的子物体，跳过设置");
            }
        }
    }

    /// <summary>
    /// 切换标签页时的通用UI状态设置（封装武器/食物标签的重复逻辑）
    /// </summary>
    /// <param name="targetPanel">目标切换的面板类型</param>
    private void SwitchTabUIState(CurrentPanel targetPanel)
    {
        // 先重置所有标签的激活状态为禁用
        SetChildObjectsActive(UIMenuFood, new[] { 1, 2 }, false);
        SetChildObjectsActive(UIMenuWeapon, new[] { 1, 2 }, false);

        // 根据目标面板激活对应标签的子物体
        switch (targetPanel)
        {
            case CurrentPanel.Weapon:
                SetChildObjectsActive(UIMenuWeapon, new[] { 1, 2 }, true);
                UITabName.GetComponent<Text>().text = "武器";
                UINumText.GetComponent<Text>().text = "武器1/1000";
                break;
            case CurrentPanel.Food:
                SetChildObjectsActive(UIMenuFood, new[] { 1, 2 }, true);
                UITabName.GetComponent<Text>().text = "食物";
                UINumText.GetComponent<Text>().text = "食物1/1000";
                break;
            
        }
    }

    private void InitSelectFirstWeapon()
    {
        List<PackageLocalWeaponItem> weaponList = GameManager.Instance.GetSortPackageLocalWeaponData();
        if (weaponList != null && weaponList.Count > 0)
        {
            // 赋值选中UID，会自动触发RefreshDetail刷新右侧详情
            chooseWeaponUID = weaponList[0].uid;
        }
        else
        {
            // 无武器清空选中、隐藏详情
            chooseWeaponUID = null;
        }
    }
}
