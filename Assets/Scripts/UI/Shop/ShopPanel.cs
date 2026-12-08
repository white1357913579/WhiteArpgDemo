using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.WSA;

public class ShopPanel : BasePanel
{
    public Transform UIMenu;
    public Transform UIMenuWeapon;
    public Transform UIMenuFood;
    public Transform UITabName;
    public Transform UICoinNumText;
    public Transform UICloseBtn;
    public Transform UICenter;
    public Transform UIScrollView;
    public Transform UIDetailPanel;
    public Transform UILeftBtn;
    public Transform UIRightBtn;
    public Transform UIBottomMenus;
    public Transform UIDetailBtn;

    public GameObject ShopUIWeaponItemPrefab;
    public GameObject ShopUIFoodItemPrefab;
    public GameObject floatPrefab;

    public Transform floatPoint;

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

    public enum CurrentPanel
    {
        Weapon,
        Food,
    }

    //当前处于什么界面
    public CurrentPanel curPanel = CurrentPanel.Weapon;
    override protected void Awake()
    {
        InitUI();
    }

    private void OnEnable()
    {
        InitSelectFirstWeapon();
    }

    private void Start()
    {
        RefreshUI();
        RefreshCoinUI();
    }

    private void InitUI()
    {
        InitUIName();
        InitClick();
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
                    ShopLocalWeaponItem localItem = GameManager.Instance.GetShopLocalWeaponItemByUID(chooseWeaponUID);

                    ShowDetailPanelByIndex(1);

                    //刷新详情界面
                    UIDetailPanel.GetChild(1).GetComponent<ShopWeaponDetail>().RefreshShopWeapon(localItem, this);

                }
                break;
            case CurrentPanel.Food:
                {
                    //找到uid对应的动态数据
                    ShopLocalFoodItem localFoodItem = GameManager.Instance.GetShopLocalFoodItemByUID(chooseFoodUID);

                    ShowDetailPanelByIndex(0);

                    //刷新详情界面
                    UIDetailPanel.GetChild(0).GetComponent<ShopFoodDetail>().RefreshShopFood(localFoodItem, this);
                }
                break;
        }
    }

    private void RefreshScroll()
    {
        RectTransform scrollContent = UIScrollView.GetComponent<ScrollRect>().content;

        for (int i = 0; i < scrollContent.childCount; i++)
        {
            Destroy(scrollContent.GetChild(i).gameObject);
        }

        switch (curPanel)
        {
            case CurrentPanel.Weapon:
                {
                    foreach (ShopLocalWeaponItem localData in GameManager.Instance.GetSortShopLocalWeaponData())
                    {

                        Transform ShopUIWeaponItem = Instantiate(ShopUIWeaponItemPrefab.transform, scrollContent) as Transform;

                        ShopWeaponCell shopWeaponCell = ShopUIWeaponItem.GetComponent<ShopWeaponCell>();

                        shopWeaponCell.Refresh(localData, this);
                    }
                }
                break;

            case CurrentPanel.Food:
                {
                    foreach (ShopLocalFoodItem localData in GameManager.Instance.GetSortShopLocalFoodData())
                    {

                        Transform ShopUIFoodItem = Instantiate(ShopUIFoodItemPrefab.transform, scrollContent) as Transform;

                        ShopFoodCell shopFoodCell = ShopUIFoodItem.GetComponent<ShopFoodCell>();

                        shopFoodCell.Refresh(localData, this);
                    }
                }
                break;
        }
    }

    private void InitUIName()
    {
        UIMenu = transform.Find("TopCenter/Menus");
        UIMenuWeapon = transform.Find("TopCenter/Menus/Weapon");
        UIMenuFood = transform.Find("TopCenter/Menus/Food");
        UITabName = transform.Find("LeftTop/TabName");
       
        UICoinNumText = transform.Find("RightTop/Coin/CoinNumText");
        UICloseBtn = transform.Find("RightTop/Close");
        UICenter = transform.Find("Center");
        UIScrollView = transform.Find("Center/Scroll View");
        UIDetailPanel = transform.Find("Center/DetailPanel");
        UILeftBtn = transform.Find("Center/TurnLeft");
        UIRightBtn = transform.Find("Center/TurnRight");

        UIBottomMenus = transform.Find("Bottom/BottomMenus");
        UIDetailBtn = transform.Find("Bottom/BottomMenus/Buy");

        UIBottomMenus.gameObject.SetActive(true);
    }

    private void InitClick()
    {
        UIMenuWeapon.GetComponent<Button>().onClick.AddListener(OnClickWeapon);
        UIMenuFood.GetComponent<Button>().onClick.AddListener(OnClickFood);
        UICloseBtn.GetComponent<Button>().onClick.AddListener(OnClickClose);
        UILeftBtn.GetComponent<Button>().onClick.AddListener(OnClickLeft);
        UIRightBtn.GetComponent<Button>().onClick.AddListener(OnClickRight);

        UIDetailBtn.GetComponent<Button>().onClick.AddListener(OnBuy);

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
        List<ShopLocalFoodItem> foodList = GameManager.Instance.GetSortShopLocalFoodData();
        // 自动选中第一个食物
        if (foodList != null && foodList.Count > 0)
        {
            if (chooseFoodUID == null)
                chooseFoodUID = foodList[0].uid;
            else
                RefreshDetail();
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

                    // 获取食物列表并自动选中第一个
                    List<ShopLocalFoodItem> foodList = GameManager.Instance.GetSortShopLocalFoodData();
                    if (foodList != null && foodList.Count > 0)
                    {
                        if (chooseFoodUID == null)
                            chooseFoodUID = foodList[0].uid;
                        else
                            RefreshDetail();
                    }
                }
                break;
            case CurrentPanel.Food:
                    return;    
        }

    }

    private void OnBuy()
    {

        GameObject toastObj = Instantiate(floatPrefab, floatPoint);
        toastObj.transform.SetParent(floatPoint, false);
        TipToast toast = toastObj.GetComponent<TipToast>();

        print(">>>>> OnBuy");
        switch (curPanel)
        {
             

            case CurrentPanel.Weapon:
                {
                    //获取商店数据
                    ShopLocalWeaponItem shopWeapon = GameManager.Instance.GetShopLocalWeaponItemByUID(chooseWeaponUID);
                    if (shopWeapon == null)
                        return;
                    ShopTableWeaponItem shopWeaponTable = GameManager.Instance.GetShopWeaponItemById(shopWeapon.id);
                    if (shopWeaponTable == null)
                        return;

                    //扣金币
                    bool buySuccess = PlayerCurrency.Instance.DeductGold(shopWeaponTable.price);

                    if (!buySuccess)
                    {
                        toast?.ShowTip("金币不足，无法购买!");
                        return;
                    }

                    //转换背包数据
                    PackageLocalWeaponItem newWeapon = ConvertShopWeaponToPackageItem(shopWeapon);

                    //添加到背包本地数据并持久化
                    PackageLocalWeaponData.Instance.weaponItems.Add(newWeapon);
                    PackageLocalWeaponData.Instance.SaveWeaponPackage();

                    toast?.ShowTip("购买成功!");
                    //更新金币UI
                    RefreshCoinUI();

                    if (TaskManager.Instance != null && TaskManager.Instance.currentTaskData != null)
                    {
                        TaskManager.Instance.currentTaskData.TriggerProgressUpdate();
                    }
                }
                break;
            case CurrentPanel.Food:
                {
                    //获取商店数据
                    ShopLocalFoodItem shopFood = GameManager.Instance.GetShopLocalFoodItemByUID(chooseFoodUID);
                    if (shopFood == null)
                        return;
                    ShopTableFoodItem shopFoodTable = GameManager.Instance.GetShopFoodItemById(shopFood.id);
                    if (shopFoodTable == null)
                        return;

                    //扣金币
                    bool buySuccess = PlayerCurrency.Instance.DeductGold(shopFoodTable.price);
                    if (!buySuccess)
                    {
                        toast?.ShowTip("金币不足，无法购买!");
                        return;
                    }

                    //转换背包数据
                    int targetId = shopFood.id;
                    PackageLocalFoodItem existFood = GameManager.Instance.GetPackageLocalFoodItemById(targetId);
                    if (existFood != null)
                    {
                        // 已有：数量+1，不新建格子
                        existFood.number += 1;
                    }
                    else
                    {
                        // 没有：新建一条新格子
                        PackageLocalFoodItem newFood = ConvertShopFoodToPackageFood(shopFood);
                        PackageLocalFoodData.Instance.foodItems.Add(newFood);
                    }

                    //数据持久化
                    PackageLocalFoodData.Instance.SaveFoodPackage();

                    toast?.ShowTip("购买成功!");
                    //更新金币UI
                    RefreshCoinUI();

                    if (TaskManager.Instance != null && TaskManager.Instance.currentTaskData != null)
                    {
                        TaskManager.Instance.currentTaskData.TriggerProgressUpdate();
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
                
                break;
            case CurrentPanel.Food:
                SetChildObjectsActive(UIMenuFood, new[] { 1, 2 }, true);
                
                break;

        }
    }

    private PackageLocalWeaponItem ConvertShopWeaponToPackageItem(ShopLocalWeaponItem shopLocal)
    {
        PackageLocalWeaponItem item = new PackageLocalWeaponItem();
        item.uid = Guid.NewGuid().ToString(); // 唯一ID
        item.id = shopLocal.id;
        item.level = shopLocal.level;
        item.num = 1;
        item.isNew = true; // 新购买标记
        return item;
    }

    private PackageLocalFoodItem ConvertShopFoodToPackageFood(ShopLocalFoodItem shopLocal)
    {
        PackageLocalFoodItem food = new PackageLocalFoodItem();
        
        food.uid = Guid.NewGuid().ToString();
        food.id = shopLocal.id;
        food.number = 1;
        food.isNew = true;
       
        return food;
    }

    private void InitSelectFirstWeapon()
    {
        List<ShopLocalWeaponItem> weaponList = GameManager.Instance.GetSortShopLocalWeaponData();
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
