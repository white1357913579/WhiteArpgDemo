using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodUsedEventArgs : EventArgs
{
    public PackageLocalFoodItem foodItem;
    public PackageTableFoodItem foodData;

    public FoodUsedEventArgs(PackageLocalFoodItem foodItem, PackageTableFoodItem foodData)
    {
        this.foodItem = foodItem;
        this.foodData = foodData;
    }
}

public static class FoodEventManager
{
    public static event EventHandler<FoodUsedEventArgs> OnFoodUsed;

    public static void UseFood(PackageLocalFoodItem foodItem, PackageTableFoodItem foodData)
    {
        OnFoodUsed?.Invoke(null, new FoodUsedEventArgs(foodItem, foodData));
    }
}
