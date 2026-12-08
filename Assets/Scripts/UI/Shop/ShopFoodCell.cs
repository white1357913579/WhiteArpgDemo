using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopFoodCell : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Transform UIIcon;
    public Transform UIName;
    public Transform UIPrice;

    public ShopLocalFoodItem shopLocalFoodData;

    public ShopTableFoodItem shopTableFoodItem;

    public ShopPanel uiParent;

    private void Awake()
    {
        InitUIName();

      
    }

    private void InitUIName()
    {
        UIIcon = transform.Find("Commodity/Icon");
        UIName = transform.Find("WeaponNameText");
        UIPrice = transform.Find("Coin/Price");
    }


    public void Refresh(ShopLocalFoodItem shopLocalFoodData, ShopPanel uiParent)
    {
        this.shopLocalFoodData = shopLocalFoodData;
        this.shopTableFoodItem = GameManager.Instance.GetShopFoodItemById(shopLocalFoodData.id);
        this.uiParent = uiParent;

        //获取名字
        UIName.GetComponent<Text>().text = this.shopTableFoodItem.name.ToString();
        //获取价格
        UIPrice.GetComponent<Text>().text = this.shopTableFoodItem.price.ToString();
        //物品图片
        Texture2D t = (Texture2D)Resources.Load(this.shopTableFoodItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
        UIIcon.GetComponent<Image>().sprite = temp;

    }

    public void OnPointerClick(PointerEventData eventData)
    {

        if (this.uiParent.chooseFoodUID == this.shopLocalFoodData.uid)
            return;

        this.uiParent.chooseFoodUID = this.shopLocalFoodData.uid;

    }

    public void OnPointerEnter(PointerEventData eventData)
    {

    }

    public void OnPointerExit(PointerEventData eventData)
    {

    }
}
