using BehaviorDesigner.Runtime.Tasks.Unity.UnityRenderer;
using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour 
{
   
    private static GameManager _instance;

    public Player player;

    public bool ExitPanel;


    public static GameManager Instance
    {
        get
        {
            return _instance;
        }
    }

    private PackageTable packageTable;

    private ShopTable shopTable;

    [SerializeField] GameObject[] uiElementsToHideDuringDialogue;

    public bool isOpenningPanel;

    public CinemachineVirtualCamera vCam;
    public CinemachineInputProvider _cmInputProvider;

    public Dictionary<string, int> enemyKillRecord = new Dictionary<string, int>();

    private void Awake()
    {
        _instance = this;
        DontDestroyOnLoad(gameObject);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        PlayerCurrency.Instance.LoadGold();

        _cmInputProvider = vCam.GetComponent<CinemachineInputProvider>();
    }

   
    public void EnterPackage()
    {
        
        MouseMamager.MainInstance.EnterPanel();

        UIManager.Instance.OpenPanel(UIConst.PackagePanel);

        player.Input.PlayerActions.Disable();

        _cmInputProvider.enabled = false;

        SetUIVisibility(false);

        isOpenningPanel = true;
        
    }

    public void EnterShop()
    {
        ExitPanel = false;

        MouseMamager.MainInstance.EnterPanel();

        UIManager.Instance.OpenPanel(UIConst.ShopPanel);

        player.Input.PlayerActions.Disable();
    }

    public void EnterTask()
    {
        MouseMamager.MainInstance.EnterPanel();

        UIManager.Instance.OpenPanel(UIConst.TaskPanel);

        player.Input.PlayerActions.Disable();

        _cmInputProvider.enabled = false;

        SetUIVisibility(false);

        isOpenningPanel = true;

       
    }

    public void DeletePackageItems(List<string> uids,CurrentPanel currentPanel)
    {
       
        switch (currentPanel)
        {
            case CurrentPanel.Weapon:
                {
                    foreach (string uid in uids)
                    {
                        DeletePackageWeaponItem(uid);
                    }

                    PackageLocalWeaponData.Instance.SaveWeaponPackage();
                }
                

                break;

            case CurrentPanel.Food:
                {
                    foreach (string uid in uids)
                    {
                        DeletePackageFoodItem(uid);
                    }
                }
                break;
        }

       
    }

    private void DeletePackageWeaponItem(string uid, bool needSave = true)
    {

        PackageLocalWeaponItem packageLocalItem = GetPackageLocalItemByUID(uid);

        if (packageLocalItem == null)
            return;

        PackageLocalWeaponData.Instance.weaponItems.Remove(packageLocalItem);

        if(needSave)
        {
            PackageLocalWeaponData.Instance.SaveWeaponPackage();
        }
    }

    private void DeletePackageFoodItem(string uid, bool needSave = true)
    {

        PackageLocalFoodItem packageLocalFoodItem = GetPackageLocalFoodItemByUID(uid);

        if (packageLocalFoodItem == null)
            return;

        PackageLocalFoodData.Instance.foodItems.Remove(packageLocalFoodItem);

        if (needSave)
        {
            PackageLocalFoodData.Instance.SaveFoodPackage();
        }
    }

    public PackageTable GetPackageTable()
    {
        if(packageTable == null)
        {
            packageTable = Resources.Load<PackageTable>("PackageTableData/PackageTable");
        }
        return packageTable;
    }

    public ShopTable GetShopTable()
    {
        if (shopTable == null)
        {
            shopTable = Resources.Load<ShopTable>("ShopTableData/ShopTable");
        }

        return shopTable;
    }

    public List<PackageLocalWeaponItem> GetPackageLocalWeaponData()
    {
     
        return PackageLocalWeaponData.Instance.LoadWeaponPackage();
    }

    
    public List<PackageLocalFoodItem> GetPackageLocalFoodData()
    {
        return PackageLocalFoodData.Instance.LoadFoodPackage();
    }

    public List<ShopLocalWeaponItem> GetShopLocalWeaponData()
    {
        return ShopLocalWeaponData.Instance.LoadWeaponShop();
    }

    public List<ShopLocalFoodItem> GetShopLocalFoodData()
    {
        return ShopLocalFoodData.Instance.LoadFoodShop();
    }

    public PackageTableItem GetPackageWeaponItemById(int id)
    {
        
            List<PackageTableItem> packageDataList = GetPackageTable().DataList;

            foreach (PackageTableItem item in packageDataList)
            {
                if (item.id == id)
                {
                    return item;
                }

            }
        
        return null;
    }

    public PackageTableFoodItem GetPackageFoodItemById(int id)
    {

        List<PackageTableFoodItem> packageDataList = GetPackageTable().FoodDataList;

        foreach (PackageTableFoodItem item in packageDataList)
        {
            if (item.id == id)
            {
                return item;
            }

        }


        return null;
    }

    public ShopTableWeaponItem GetShopWeaponItemById(int id)
    {

        List<ShopTableWeaponItem> weaponDataList = GetShopTable().WeaponDataList;

        foreach (ShopTableWeaponItem item in weaponDataList)
        {
            if (item.id == id)
            {
                return item;
            }
        }
        return null;
    }

    public ShopTableFoodItem GetShopFoodItemById(int id)
    {

        List<ShopTableFoodItem> foodDataList = GetShopTable().FoodDataList;
        foreach (ShopTableFoodItem item in foodDataList)
        {
            if (item.id == id)
            {
                return item;
            }
        }
        return null;
    }

    public PackageLocalWeaponItem GetPackageLocalItemByUID(string uid)
    {
        List<PackageLocalWeaponItem> packageDataList = GetPackageLocalWeaponData();

        foreach(PackageLocalWeaponItem item in packageDataList)
        {
            if(item.uid == uid)
            {
                return item;
            }
        }
        return null;
    }

    public PackageLocalFoodItem GetPackageLocalFoodItemByUID(string uid)
    {
        List<PackageLocalFoodItem> packageDataList = GetPackageLocalFoodData();

        foreach (PackageLocalFoodItem item in packageDataList)
        {
            if (item.uid == uid)
            {
                return item;
            }
        }
        return null;
    }

    public ShopLocalWeaponItem GetShopLocalWeaponItemByUID(string uid)
    {
        List<ShopLocalWeaponItem> weaponDataList = GetShopLocalWeaponData();

        foreach (ShopLocalWeaponItem item in weaponDataList)
        {
            if (item.uid == uid)
            {
                return item;
            }
        }
        return null;
    }

    public ShopLocalFoodItem GetShopLocalFoodItemByUID(string uid)
    {
        List<ShopLocalFoodItem> foodDataList = GetShopLocalFoodData();

        foreach (ShopLocalFoodItem item in foodDataList)
        {
            if (item.uid == uid)
            {
                return item;
            }
        }
        return null;
    }

    public PackageLocalFoodItem GetPackageLocalFoodItemById(int id)
    {
        List<PackageLocalFoodItem> foodList = GetPackageLocalFoodData();
        foreach (var food in foodList)
        {
            if (food.id == id)
                return food;
        }
        return null;
    }

    public List<PackageLocalWeaponItem> GetSortPackageLocalWeaponData()
    {
        List<PackageLocalWeaponItem> localItems = PackageLocalWeaponData.Instance.LoadWeaponPackage();

        Debug.Log(localItems.Count);

        localItems.Sort(new PackageItemComparer());

        return localItems;
    }

    public List<PackageLocalFoodItem> GetSortPackageLocalFoodData()
    {
        List<PackageLocalFoodItem> localItems = PackageLocalFoodData.Instance.LoadFoodPackage();

        localItems.Sort(new PackageFoodItemComparer());

        return localItems;
    }

    public List<ShopLocalWeaponItem> GetSortShopLocalWeaponData()
    {
        List<ShopLocalWeaponItem> localItems = ShopLocalWeaponData.Instance.LoadWeaponShop();

        localItems.Sort(new ShopWeaponItemComparer());

        return localItems;
    }

    public List<ShopLocalFoodItem> GetSortShopLocalFoodData()
    {
        List<ShopLocalFoodItem> localItems = ShopLocalFoodData.Instance.LoadFoodShop();

        localItems.Sort(new ShopFoodItemComparer());

        return localItems;
    }

    public int GetPlayerFoodTotalCount(int targetFoodId)
    {
        List<PackageLocalFoodItem> allFood = GetPackageLocalFoodData();
        int total = 0;
        foreach (var food in allFood)
        {
            if (food.id == targetFoodId)
            {
                total += food.number;
            }
        }
        return total;
    }

    public int GetPlayerWeaponTotalCount(int targetFoodId)
    {
        List<PackageLocalWeaponItem> allWeapon = GetPackageLocalWeaponData();
        int total = 0;
        foreach (var weapon in allWeapon)
        {
            if (weapon.id == targetFoodId)
            {
                total += weapon.num;
            }
        }
        return total;
    }

  
    public bool CheckCollectTaskComplete(CurrentTask_SO taskData)
    {
        if (taskData.taskType != TaskType.collect || taskData.collectItems == null || taskData.collectItems.Count == 0)
            return false;

        // 遍历所有收集目标，全部满足数量才算完成
        foreach (var target in taskData.collectItems)
        {
            int ownCount;

            if (target.itemType == CollectItemType.Food)
            {
                ownCount = GetPlayerFoodTotalCount(target.ItemId);

                if (ownCount < target.ItemCount)
                {
                    return false;
                }
            }
            else if (target.itemType == CollectItemType.Weapon)
            {
                ownCount = GetPlayerWeaponTotalCount(target.ItemId);

                if (ownCount < target.ItemCount)
                {
                    return false;
                }
            }
          
            
        }
        // 所有收集物品数量达标
        return true;
    }

    public bool CheckExterminateTaskComplete(CurrentTask_SO taskData)
    {
        if (taskData.taskType != TaskType.exterminate || taskData.enemyGroups == null || taskData.enemyGroups.Count == 0)
            return false;

        foreach (var enemyTarget in taskData.enemyGroups)
        {
            int killed = GetEnemyKilledCount(enemyTarget.enemyID);
            if (killed < enemyTarget.enemyCount)
            {
                return false; // 任意一种敌人没杀够，任务未完成
            }
        }
        return true; // 全部杀够，任务完成
    }

    public void WeaponReward(int tableId, int count)
    {
        if (count <= 0) return;
        List<PackageLocalWeaponItem> weaponList = PackageLocalWeaponData.Instance.LoadWeaponPackage();

        // 查找背包内已有同ID武器
      
            PackageLocalWeaponItem newWeapon = new PackageLocalWeaponItem()
            {
                uid = Guid.NewGuid().ToString(), // 全局唯一标识
                id = tableId,
                num = count,
                level = 1, // 默认1级，可根据需求调整
                isNew = true // 标记新获得，背包UI可做红点提示
            };
            weaponList.Add(newWeapon);
        
        // 持久化保存
        PackageLocalWeaponData.Instance.SaveWeaponPackage();
        Debug.Log($"发放武器 id:{tableId} x{count} 成功");
    }

    public void FoodReward(int tableId, int count)
    {
        if (count <= 0) return;
        List<PackageLocalFoodItem> foodList = PackageLocalFoodData.Instance.LoadFoodPackage();

        PackageLocalFoodItem existItem = foodList.Find(f => f.id == tableId);
        if (existItem != null)
        {
            existItem.number += count;
        }
        else
        {
            PackageLocalFoodItem newFood = new PackageLocalFoodItem()
            {
                uid = Guid.NewGuid().ToString(),
                id = tableId,
                number = count,
                isNew = true
            };
            foodList.Add(newFood);
        }
        PackageLocalFoodData.Instance.SaveFoodPackage();
        Debug.Log($"发放食物 id:{tableId} x{count} 成功");
    }

    public void SetUIVisibility(bool visible)
    {
        foreach (GameObject uiElement in uiElementsToHideDuringDialogue)
        {
            if (uiElement != null)
                uiElement.SetActive(visible);
        }
    }

    
    public void AddEnemyKill(string enemyId)
    {
        if (enemyKillRecord.ContainsKey(enemyId))
            enemyKillRecord[enemyId]++;
        else
            enemyKillRecord[enemyId] = 1;
        Debug.Log($"击杀{enemyId}，当前数量：{enemyKillRecord[enemyId]}");

        if (TaskManager.Instance != null && TaskManager.Instance.currentTaskData != null)
        {
            TaskManager.Instance.currentTaskData.TriggerProgressUpdate();
        }

    }

    public int GetEnemyKilledCount(string enemyId)
    {
        if (enemyKillRecord.TryGetValue(enemyId, out int count))
            return count;
        return 0;
    }

    public void ClearTaskKillRecord(List<CurrentTask_SO.EnemyGroup> groups)
    {
        foreach (var g in groups)
        {
            if (enemyKillRecord.ContainsKey(g.enemyID))
                enemyKillRecord.Remove(g.enemyID);
        }
    }


   
}



public class PackageItemComparer : IComparer<PackageLocalWeaponItem>
{
 
    public int Compare(PackageLocalWeaponItem a, PackageLocalWeaponItem b)
    {
       
         PackageTableItem x = GameManager.Instance.GetPackageWeaponItemById(a.id);
         PackageTableItem y = GameManager.Instance.GetPackageWeaponItemById(b.id);

        
        //首先按Star大小排序
        Debug.Log(y.star);
        int starComparison = y.star.CompareTo(x.star);

        

        if (starComparison == 0)
        {
            int idComprison = y.id.CompareTo(x.id);
            Debug.Log(idComprison);
            if (idComprison == 0)
            {
                
                return b.level.CompareTo(a.level);
            }
            return idComprison;
        }

        return starComparison;
    }

        
        
    }

public class PackageFoodItemComparer : IComparer<PackageLocalFoodItem>
{

    public int Compare(PackageLocalFoodItem a, PackageLocalFoodItem b)
    {
        PackageTableFoodItem x = GameManager.Instance.GetPackageFoodItemById(a.id);
        PackageTableFoodItem y = GameManager.Instance.GetPackageFoodItemById(b.id);


  
        int starComparison = y.star.CompareTo(x.star);
      
        if (starComparison == 0)
        {
            int idComprison = y.id.CompareTo(x.id);

          
            if (idComprison == 0)
            {
                return b.number.CompareTo(a.number);
            }

            return idComprison;
        }

        return starComparison;
    }

    





}

public class ShopWeaponItemComparer : IComparer<ShopLocalWeaponItem>
{
    public int Compare(ShopLocalWeaponItem a, ShopLocalWeaponItem b)
    {
        ShopTableWeaponItem x = GameManager.Instance.GetShopWeaponItemById(a.id);
        ShopTableWeaponItem y = GameManager.Instance.GetShopWeaponItemById(b.id);

         return y.id.CompareTo(x.id);

    }
}

public class ShopFoodItemComparer : IComparer<ShopLocalFoodItem>
{
    public int Compare(ShopLocalFoodItem a, ShopLocalFoodItem b)
    {
        ShopTableFoodItem x = GameManager.Instance.GetShopFoodItemById(a.id);
        ShopTableFoodItem y = GameManager.Instance.GetShopFoodItemById(b.id);

        return y.id.CompareTo(x.id);

    }
}

