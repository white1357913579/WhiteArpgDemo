using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class ShopWeaponCell : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Transform UIIcon;
    public Transform UIName;
    public Transform UIPrice;

    public ShopLocalWeaponItem shopLocalWeaponData;

    public ShopTableWeaponItem shopTableWeaponItem;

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


  

    public void Refresh(ShopLocalWeaponItem shopLocalWeaponData, ShopPanel uiParent)
    {
        this.shopLocalWeaponData = shopLocalWeaponData;
        this.shopTableWeaponItem = GameManager.Instance.GetShopWeaponItemById(shopLocalWeaponData.id);
        this.uiParent = uiParent;

        //获取名字
        UIName.GetComponent<Text>().text =  this.shopTableWeaponItem.name.ToString();
        //获取价格
        UIPrice.GetComponent<Text>().text = this.shopTableWeaponItem.price.ToString();
        //物品图片
        Texture2D t = (Texture2D)Resources.Load(this.shopTableWeaponItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
        UIIcon.GetComponent<Image>().sprite = temp;

    }

    public void OnPointerClick(PointerEventData eventData)
    {

        if (this.uiParent.chooseWeaponUID == this.shopLocalWeaponData.uid)
            return;

        this.uiParent.chooseWeaponUID = this.shopLocalWeaponData.uid;

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
      
    }

    public void OnPointerExit(PointerEventData eventData)
    {
      
    }
}
