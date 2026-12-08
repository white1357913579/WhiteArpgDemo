using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "ShopTable", menuName = "Shop")]

public class ShopTable : ScriptableObject
{
   public List<ShopTableWeaponItem> WeaponDataList = new List<ShopTableWeaponItem>();
   public List<ShopTableFoodItem> FoodDataList = new List<ShopTableFoodItem>();
}

[Serializable]
public class ShopTableWeaponItem 
{
    public int id;

    public string type;

    public string name;

    public int price;

    public string imagePath;

    public string description;

    public string skillDescription;

    public int star;
}

[Serializable]
public class ShopTableFoodItem
{
    public int id;

    public string type;

    public string name;

    public int price;

    public string imagePath;

    public string description;

    public string detailDescription;

    public int star;

}
