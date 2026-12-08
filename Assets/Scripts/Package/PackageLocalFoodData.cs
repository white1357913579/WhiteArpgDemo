using System;
using System.Collections.Generic;
using UnityEngine;

public class PackageLocalFoodData
{
    private static PackageLocalFoodData _instance;
    public static PackageLocalFoodData Instance
    {
        get
        {
            if (_instance == null)
                _instance = new PackageLocalFoodData();
            return _instance;
        }
    }

    public List<PackageLocalFoodItem> foodItems;
  

    // 读取食物背包
    public List<PackageLocalFoodItem> LoadFoodPackage()
    {
        if (foodItems != null)
            return foodItems;

        if (PlayerPrefs.HasKey("PackageLocalData_Food"))
        {
            string inventoryJson = PlayerPrefs.GetString("PackageLocalData_Food");
            PackageLocalFoodData packageLocalFoodData = JsonUtility.FromJson<PackageLocalFoodData>(inventoryJson);
            foodItems = packageLocalFoodData.foodItems;
        }
        else
        {
            foodItems = new List<PackageLocalFoodItem>();
        }
        return foodItems;
    }

    // 保存食物背包
    public void SaveFoodPackage()
    {
        string inventoryJson = JsonUtility.ToJson(this);
        PlayerPrefs.SetString("PackageLocalData_Food", inventoryJson);
        PlayerPrefs.Save();
    }
}

[Serializable]
public class PackageLocalFoodItem
{
    public string uid;
    public int id;
    public int number;
    public bool isNew;
    public override string ToString()
    {
        return string.Format("[id]:{0} [num]:{1}", id, number);
    }
}