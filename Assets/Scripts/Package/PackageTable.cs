using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PackageTable", menuName = "Package")]
public class PackageTable : ScriptableObject
{
   public List<PackageTableItem> DataList = new List<PackageTableItem> ();

   public List<PackageTableFoodItem> FoodDataList = new List<PackageTableFoodItem>();

}




[Serializable]
public class PackageTableItem
{
    public int id;

    public String type;

    public int star;

    public string name;

    public string description;

    public string skillDescription;

    public string imagePath;

    public int num;

    public string weaponModePath;

    public int damage;
}


[Serializable]
public class PackageTableFoodItem
{
    public int id;

    public String type;

    public int star;

    public string name;

    public string description;

    public string detailDescription;

    public string imagePath;

    public int num;

    public int healthRestore;

}