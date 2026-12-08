using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;
public class GMCmd
{
    [MenuItem("CMcmd/读取表格")]

    public static void ReadTable()
    {
        //读取武器表格
        PackageTable packageTable = Resources.Load<PackageTable>("PackageTableData/PackageTable");
        foreach (PackageTableItem packageItem in packageTable.DataList)
        {
            Debug.Log(string.Format("【id】:{0},【name】：{1}", packageItem.id, packageItem.name));
        }

        foreach (PackageTableFoodItem packageItem in packageTable.FoodDataList)
        {
            Debug.Log(string.Format("【id】:{0},【name】：{1}", packageItem.id, packageItem.name));
        }

    }

    [MenuItem("CMcmd/创建动态背包武器测试数据")]
    public static void CreateLocalPackageData()
    {
        PackageLocalWeaponData.Instance.weaponItems = new List<PackageLocalWeaponItem>();

        for (int i = 1; i < 4; i++)
        {
            PackageLocalWeaponItem packageLocalWeaponItem = new()
            {
                uid = Guid.NewGuid().ToString(),
                id = i,
                num = i,
                level = 1,
                isNew = true,

            };
            PackageLocalWeaponData.Instance.weaponItems.Add(packageLocalWeaponItem);
        }
        PackageLocalWeaponData.Instance.SaveWeaponPackage();

    }


    [MenuItem("CMcmd/创建动态背包食物测试数据")]
    public static void CreateLocalPackageFoodData()
    {
        PackageLocalFoodData.Instance.foodItems = new List<PackageLocalFoodItem>();

        for (int i = 1; i < 4; i++)
        {
            PackageLocalFoodItem packageLocalFoodItem = new()
            {
                uid = Guid.NewGuid().ToString(),
                id = i,
                number = i,
                isNew = true,

            };
            PackageLocalFoodData.Instance.foodItems.Add(packageLocalFoodItem);
        }
        PackageLocalFoodData.Instance.SaveFoodPackage();

    }


    [MenuItem("CMcmd/读取背包武器测试数据")]
    public static void ReadLocalWeaponPackageData()
    {
        List<PackageLocalWeaponItem> readItems = PackageLocalWeaponData.Instance.LoadWeaponPackage();
        foreach (PackageLocalWeaponItem item in readItems)
        {
            Debug.Log(item);
        }
    }

    [MenuItem("CMcmd/读取背包食物测试数据")]
    public static void ReadLocalPackageFoodData()
    {
        List<PackageLocalFoodItem> readItems = PackageLocalFoodData.Instance.LoadFoodPackage();
        foreach (PackageLocalFoodItem item in readItems)
        {
            Debug.Log(item);
        }
    }



    [MenuItem("CMcmd/打开背包主界面")]
    public static void OpenPackagePanel()
    {
        UIManager.Instance.OpenPanel(UIConst.PackagePanel);

        MouseMamager.MainInstance.player.Input.enabled = false;

    }


    [MenuItem("CMcmd/创建动态商店武器测试数据")]
    public static void CreateLocalShopWeaponData()
    {
        ShopLocalWeaponData.Instance.weaponItems = new List<ShopLocalWeaponItem>();

        for (int i = 1; i < 4; i++)
        {
            ShopLocalWeaponItem shopLocalWeaponItem = new()
            {
                uid = Guid.NewGuid().ToString(),
                id = i,
                level = 1,
                
            };
            ShopLocalWeaponData.Instance.weaponItems.Add(shopLocalWeaponItem);
        }
        ShopLocalWeaponData.Instance.SaveShopWeapon();

    }

    [MenuItem("CMcmd/创建动态商店食物测试数据")]
    public static void CreateLocalShopFoodData()
    {
        ShopLocalFoodData.Instance.foodItems = new List<ShopLocalFoodItem>();

        for (int i = 1; i < 4; i++)
        {
            ShopLocalFoodItem shopLocalFoodItem = new()
            {
                uid = Guid.NewGuid().ToString(),
                id = i,
            };
            ShopLocalFoodData.Instance.foodItems.Add(shopLocalFoodItem);
        }
        ShopLocalFoodData.Instance.SaveShopFood();

    }

    [MenuItem("CMcmd/读取商店武器测试数据")]
    public static void ReadLocalShopWeaponData()
    {
        List<ShopLocalWeaponItem> readItems = ShopLocalWeaponData.Instance.LoadWeaponShop();
        foreach (ShopLocalWeaponItem item in readItems)
        {
            Debug.Log(item);
        }
    }

    [MenuItem("CMcmd/读取商店食物测试数据")]
    public static void ReadLocalShopFoodData()
    {
        List<ShopLocalFoodItem> readItems = ShopLocalFoodData.Instance.LoadFoodShop();
        foreach (ShopLocalFoodItem item in readItems)
        {
            Debug.Log(item);
        }

    }
        [MenuItem("CMcmd/打开商店主界面")]
    public static void OpenShopPanel()
    {
        UIManager.Instance.OpenPanel(UIConst.ShopPanel);

    }

    [MenuItem("CMcmd/加1000金币")]
    public static void AddGold()
    {
        PlayerCurrency.Instance.gold += 1000;

        PlayerCurrency.Instance.SaveGold();
    }
}
