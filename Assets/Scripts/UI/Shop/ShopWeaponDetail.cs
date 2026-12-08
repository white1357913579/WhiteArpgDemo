using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopWeaponDetail : MonoBehaviour
{
    public Transform UIStars;
    public Transform UIDescription;
    public Transform UIIcon;
    public Transform UITitle;
    public Transform UILevelText;
    public Transform UISkillDescription;

    private ShopLocalWeaponItem shopLocalWeaponData;
    private ShopTableWeaponItem shopTableWeaponItem;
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
        List<ShopLocalWeaponItem> weaponList = GameManager.Instance.GetShopLocalWeaponData();

        if (weaponList != null && weaponList.Count > 0)
        {
            RefreshShopWeapon(weaponList[0], null);
        }
        else
        {
            Debug.Log("商店没有武器");
        }
    }

    private void InitUIName()
    {
        UIStars = transform.Find("Center/Stars");

        UIDescription = transform.Find("Center/Description");

        UIIcon = transform.Find("Center/Icon");

        UITitle = transform.Find("Top/Title");

        UILevelText = transform.Find("Bottom/LevelPanel/LevelText");

        UISkillDescription = transform.Find("Bottom/SkillDescription");
    }

    public void RefreshShopWeapon(ShopLocalWeaponItem shopLocalWeaponData, ShopPanel uiParent)
    {

        if (shopLocalWeaponData == null)
            return;

        this.shopLocalWeaponData = shopLocalWeaponData;
        this.shopTableWeaponItem = GameManager.Instance.GetShopWeaponItemById(shopLocalWeaponData.id);
        this.uiParent = uiParent;

        //等级
        UILevelText.GetComponent<Text>().text = string.Format("Lv.{0}/90", this.shopLocalWeaponData.level.ToString());
        //简短描述
        UIDescription.GetComponent<Text>().text = this.shopTableWeaponItem.description;
        //详细描述
        UISkillDescription.GetComponent<Text>().text = this.shopTableWeaponItem.skillDescription;
        //物品名称
        UITitle.GetComponent<Text>().name = this.shopTableWeaponItem.name;
        //物体图片
        Texture2D t = (Texture2D)Resources.Load(this.shopTableWeaponItem.imagePath);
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

            if (this.shopTableWeaponItem.star > i)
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

