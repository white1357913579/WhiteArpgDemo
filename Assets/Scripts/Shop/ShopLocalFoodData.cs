using System.Collections.Generic;
using UnityEngine;

public class ShopLocalFoodData
{
    private static ShopLocalFoodData _instance;
    public static ShopLocalFoodData Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ShopLocalFoodData();
            return _instance;
        }
    }

    public List<ShopLocalFoodItem> foodItems;
    

    // 读取食物
    public List<ShopLocalFoodItem> LoadFoodShop()
    {
        if (foodItems != null)
            return foodItems;

        if (PlayerPrefs.HasKey("ShopLocalData_Food"))
        {
            string inventoryJson = PlayerPrefs.GetString("ShopLocalData_Food");
            ShopLocalFoodData shopLocalFoodData = JsonUtility.FromJson<ShopLocalFoodData>(inventoryJson);
            foodItems = shopLocalFoodData.foodItems;
        }
        else
        {
            foodItems = new List<ShopLocalFoodItem>();
        }
        return foodItems;
    }

    // 保存食物
    public void SaveShopFood()
    {
        string inventoryJson = JsonUtility.ToJson(this);
        PlayerPrefs.SetString("ShopLocalData_Food", inventoryJson);
        PlayerPrefs.Save();
    }
}

[System.Serializable]
public class ShopLocalFoodItem
{
    public string uid;
    public int id;
    public override string ToString()
    {
        return string.Format("[id]:{0} ", id);
    }
}
