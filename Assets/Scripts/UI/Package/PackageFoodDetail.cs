using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PackageFoodDetail : MonoBehaviour
{
    public Transform UIStars;
    public Transform UIDescription;
    public Transform UIIcon;
    public Transform UITitle;
    public Transform UIDetailDescription;

    private PackageLocalFoodItem packageLocalFoodData;
    private PackageTableFoodItem packageTableFoodItem;
    private PackagePanel uiParent;

    

   
    private void Awake()
    {
        InitUIName();
    }

    private void Start()
    {
        InitFreshUI();
    }

    private void InitFreshUI()
    {
        List<PackageLocalFoodItem> foodList = GameManager.Instance.GetPackageLocalFoodData();

        if (foodList != null && foodList.Count > 0)
        {
            RefreshFood(foodList[0], null);
        }
        else
        {
            Debug.Log("背包没有食物");
        }
    }

    private void InitUIName()
    {
        UIStars = transform.Find("Center/Stars");

        UIDescription = transform.Find("Center/Description");

        UIIcon = transform.Find("Center/Icon");

        UITitle = transform.Find("Top/Title");

        UIDetailDescription = transform.Find("Bottom/Description");
    }

    public void RefreshFood(PackageLocalFoodItem packageLocalFoodData, PackagePanel uiParent)
    {
        if (packageLocalFoodData == null)
            return;

        this.packageLocalFoodData = packageLocalFoodData;
        this.packageTableFoodItem = GameManager.Instance.GetPackageFoodItemById(packageLocalFoodData.id);
        this.uiParent = uiParent;
        


        //简短描述
        UIDescription.GetComponent<Text>().text = this.packageTableFoodItem.description;
        //详细描述
        UIDetailDescription.GetComponent<Text>().text = this.packageTableFoodItem.detailDescription;
        //物品名称
        UITitle.GetComponent<Text>().text = this.packageTableFoodItem.name;
        //物体图片
        Texture2D t = (Texture2D)Resources.Load(this.packageTableFoodItem.imagePath);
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

            if (this.packageTableFoodItem.star > i)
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

