using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCurrency
{
    private static PlayerCurrency _instance;
    public static PlayerCurrency Instance
    {
        get
        {
            if (_instance == null) _instance = new PlayerCurrency();
            return _instance;
        }
    }

    // 玩家金币
    public int gold;
    // 读取金币
    public void LoadGold()
    {
        gold = PlayerPrefs.GetInt("PlayerGold", 1000); // 默认1000金币
    }
    // 保存金币
    public void SaveGold()
    {
        PlayerPrefs.SetInt("PlayerGold", gold);
        PlayerPrefs.Save();
    }
    // 扣金币 返回是否购买成功
    public bool DeductGold(int cost)
    {
        if (gold >= cost)
        {
            gold -= cost;
            SaveGold();
            return true;
        }
        Debug.LogWarning("金币不足，无法购买");
        return false;
    }

    //增加金币
    public void  AddGold(int num)
    {
        gold += num;
        SaveGold();
    }
}
