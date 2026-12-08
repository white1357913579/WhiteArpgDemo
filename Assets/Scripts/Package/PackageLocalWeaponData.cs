using System;
using System.Collections.Generic;
using UnityEngine;

public class PackageLocalWeaponData
{
    private static PackageLocalWeaponData _instance;
    public static PackageLocalWeaponData Instance
    {
        get
        {
            if (_instance == null)
                _instance = new PackageLocalWeaponData();
            return _instance;
        }
    }

    public List<PackageLocalWeaponItem> weaponItems;
    

    // ¶ÁÈ¡ÎäÆ÷±³°ü
    public List<PackageLocalWeaponItem> LoadWeaponPackage()
    {
        if (weaponItems != null)
            return weaponItems;

        if (PlayerPrefs.HasKey("PackageLocalData_Weapon"))
        {
            string inventoryJson = PlayerPrefs.GetString("PackageLocalData_Weapon");
            PackageLocalWeaponData packageLocalWeaponData = JsonUtility.FromJson<PackageLocalWeaponData>(inventoryJson);
            weaponItems = packageLocalWeaponData.weaponItems;
        }
        else
        {
            weaponItems = new List<PackageLocalWeaponItem>();
        }
        return weaponItems;
    }

    // ±£´æÎäÆ÷±³°ü
    public void SaveWeaponPackage()
    {
        string inventoryJson = JsonUtility.ToJson(this);
        PlayerPrefs.SetString("PackageLocalData_Weapon", inventoryJson);
        PlayerPrefs.Save();
    }
}

[Serializable]
public class PackageLocalWeaponItem
{
    public string uid;
    public int id;
    public int num;
    public int level;
    public bool isNew;
    public override string ToString()
    {
        return string.Format("[id]:{0} [num]:{1}", id, num);
    }
}
