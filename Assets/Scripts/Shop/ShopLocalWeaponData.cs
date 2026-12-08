using System.Collections.Generic;
using UnityEngine;

public class ShopLocalWeaponData
{
    private static ShopLocalWeaponData _instance;
    public static ShopLocalWeaponData Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ShopLocalWeaponData();
            return _instance;
        }
    }

    public List<ShopLocalWeaponItem> weaponItems;
    

    // ∂¡»°Œ‰∆˜
    public List<ShopLocalWeaponItem> LoadWeaponShop()
    {
        if (weaponItems != null)
            return weaponItems;

        if (PlayerPrefs.HasKey("ShopLocalData_Weapon"))
        {
            string inventoryJson = PlayerPrefs.GetString("ShopLocalData_Weapon");
            ShopLocalWeaponData shopLocalWeaponData = JsonUtility.FromJson<ShopLocalWeaponData>(inventoryJson);
            weaponItems = shopLocalWeaponData.weaponItems;
        }
        else
        {
            weaponItems = new List<ShopLocalWeaponItem>();
        }
        return weaponItems;
    }

    // ±£¥ÊŒ‰∆˜
    public void SaveShopWeapon()
    {
        string inventoryJson = JsonUtility.ToJson(this);
        PlayerPrefs.SetString("ShopLocalData_Weapon", inventoryJson);
        PlayerPrefs.Save();
    }
}

[System.Serializable]
public class ShopLocalWeaponItem
{
    public string uid;
    public int id;
    public int level;
    public override string ToString()
    {
        return string.Format("[id]:{0} ", id);
    }
}