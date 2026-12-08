using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PackageWeaponDetail : MonoBehaviour
{
    public Transform UIStars;
    public Transform UIDescription;
    public Transform UIIcon;
    public Transform UITitle;
    public Transform UILevelText;
    public Transform UISkillDescription;

    private PackageLocalWeaponItem packageLocalData;
    private PackageTableItem packageTableItem;
    private PackagePanel uiParent;

    private void Awake()
    {
        InitUIName();
    }

    private void InitUIName()
    {
        UIStars = transform.Find("Center/Stars");

        UIDescription = transform.Find("Center/Description");

        UIIcon = transform.Find("Center/Icon");

        UITitle = transform.Find("Top/Title");

        UILevelText = transform.Find("Bottom/LevelPanel/LevelText");

        UISkillDescription = transform.Find("Bottom/Description");
    }

    public void RefreshWeapon(PackageLocalWeaponItem packageLocalData, PackagePanel uiParent)
    {

        if (packageLocalData == null)
            return;

        this.packageLocalData = packageLocalData;
        this.packageTableItem = GameManager.Instance.GetPackageWeaponItemById(packageLocalData.id);
        this.uiParent = uiParent;

         

        //等级
        UILevelText.GetComponent<Text>().text = string.Format("Lv.{0}/90", this.packageLocalData.level.ToString());
        //简短描述
        UIDescription.GetComponent<Text>().text = this.packageTableItem.description;
        //详细描述
        UISkillDescription.GetComponent<Text>().text = this.packageTableItem.skillDescription;
        //物品名称
        UITitle.GetComponent<Text>().text = this.packageTableItem.name;
        //物体图片
        Texture2D t = (Texture2D)Resources.Load(this.packageTableItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
        UIIcon.GetComponent<Image>().sprite = temp;
        //星级
        RefreshStars();
    }

    public void RefreshStars()
    {
        for (int i = 0; i < UIStars.childCount; i++)
        {
            Transform star = UIStars.GetChild(i);

            if (this.packageTableItem.star > i)
            {
                star.gameObject.SetActive(true);
            }
            else
            {
                star.gameObject.SetActive(false);
            }
        }
    }
}

