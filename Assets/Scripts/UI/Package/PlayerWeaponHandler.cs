using System.Collections.Generic;
using UnityEngine;

public class PlayerWeaponHandler : MonoBehaviour
{
    public Player player;
    public PackageLocalWeaponItem currentWeaponData;
    private int _weaponDamageCache = 0;

    public static PlayerWeaponHandler Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // 从背包加载默认武器
        LoadDefaultWeaponFromPackage();
    }

    /// <summary>
    /// 从背包数据中加载默认武器
    /// </summary>
    private void LoadDefaultWeaponFromPackage()
    {
        // 获取背包中的所有武器
        List<PackageLocalWeaponItem> weaponList = GameManager.Instance.GetPackageLocalWeaponData();

        if (weaponList == null || weaponList.Count == 0)
        {
            Debug.Log("背包中没有武器，使用默认配置");
            return;
        }

        // 获取第一个武器（或者按星级/等级排序后取第一个）
        PackageLocalWeaponItem firstWeapon = weaponList[0];

        // 获取武器配置表数据
        PackageTableItem weaponTableData = GameManager.Instance.GetPackageWeaponItemById(firstWeapon.id);
        if (weaponTableData == null)
        {
            Debug.LogWarning($"找不到武器配置，ID: {firstWeapon.id}");
            return;
        }

        // 设置为当前武器
        currentWeaponData = firstWeapon;
        _weaponDamageCache = weaponTableData.damage;

        EquipWeapon(firstWeapon, weaponTableData);

        Debug.Log($"从背包加载默认武器: {weaponTableData.name}，伤害: {_weaponDamageCache}");
    }

    public void EquipWeapon(PackageLocalWeaponItem weaponData, PackageTableItem weaponTableData)
    {
        UnequipWeapon();

        string modelPath = weaponTableData.weaponModePath;
        GameObject weaponPrefab = Resources.Load<GameObject>(modelPath);
        if (weaponPrefab == null)
        {
            Debug.LogError($"找不到武器模型: {modelPath}");
            return;
        }

        // 销毁旧的武器模型
        if (player.weapon != null)
        {
            Destroy(player.weapon);
        }

        // 实例化新武器
        player.weapon = Instantiate(weaponPrefab, player.wrist);
        player.weapon.gameObject.SetActive(false);

        currentWeaponData = weaponData;
        _weaponDamageCache = weaponTableData.damage;

        Debug.Log($"装备武器: {weaponTableData.name}，伤害: {_weaponDamageCache}");
    }

    public void UnequipWeapon()
    {
        if (player.weapon != null)
        {
            Destroy(player.weapon);
            player.weapon = null;
        }
        currentWeaponData = null;
        _weaponDamageCache = 0;
    }

    public int GetCurrentWeaponDamage()
    {
        return _weaponDamageCache;
    }

    public string GetCurrentEquipWeaponUID()
    {
        if (currentWeaponData == null)
            return null;
        return currentWeaponData.uid;
    }
}