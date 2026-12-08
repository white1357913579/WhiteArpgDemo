using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopFoodDetail : MonoBehaviour
{
    public Transform UIStars;
    public Transform UIDescription;
    public Transform UIIcon;
    public Transform UITitle;
    public Transform UIDetailDescription;

    private ShopLocalFoodItem shopLocalFoodData;
    private ShopTableFoodItem shopTableFoodItem;
    private ShopPanel uiParent;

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
        Debug.Log("123123");
    }

    private void InitUIName()
    {
        UIStars = transform.Find("Center/Stars");

        UIDescription = transform.Find("Center/Description");

        UIIcon = transform.Find("Center/Icon");

        UITitle = transform.Find("Top/Title");

        UIDetailDescription = transform.Find("Bottom/Description");
    }

    public void RefreshShopFood(ShopLocalFoodItem shopLocalFoodData, ShopPanel uiParent)
    {

        if (shopLocalFoodData == null)
            return;

        this.shopLocalFoodData = shopLocalFoodData;
        this.shopTableFoodItem = GameManager.Instance.GetShopFoodItemById(shopLocalFoodData.id);
        this.uiParent = uiParent;

     
        //ºÚ∂Ã√Ë ˆ
        UIDescription.GetComponent<Text>().text = this.shopTableFoodItem.description;
        //œÍœ∏√Ë ˆ
        UIDetailDescription.GetComponent<Text>().text = this.shopTableFoodItem.detailDescription;
        //ŒÔ∆∑√˚≥∆
        UITitle.GetComponent<Text>().name = this.shopTableFoodItem.name;
        //ŒÔÃÂÕº∆¨
        Texture2D t = (Texture2D)Resources.Load(this.shopTableFoodItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
        UIIcon.GetComponent<Image>().sprite = temp;
        //–«º∂
        RefreshStars();
    }

    public void RefreshStars()
    {
        for (int i = 0; i < UIStars.childCount; i++)
        {
            Transform star = UIStars.GetChild(i);

            if (this.shopTableFoodItem.star > i)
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
