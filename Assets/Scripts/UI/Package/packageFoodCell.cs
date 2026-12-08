using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PackageFoodCell : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler

{
    public Transform UIIcon;
    public Transform UINew;
    public Transform UISelect;
    public Transform UINumber;
    public Transform UIStars;
    public Transform UIDeleteSelect;

    public PackageLocalFoodItem packageLocalFoodData;
    public PackageTableFoodItem packageTableFoodItem;
    public PackagePanel uiParent;

    public Transform UISelectAni;
    public Transform UIMouseOverAni;

    private void Awake()
    {
        InitUIName();
    }

    private void InitUIName()
    {
        UIIcon = transform.Find("Top/Icon");
        UINew = transform.Find("Top/New");
        UINumber = transform.Find("Bottom/NumberText");
        UIStars = transform.Find("Bottom/Stars");
        UISelect = transform.Find("Select");
        UIDeleteSelect = transform.Find("DeleteSelect");

        UISelectAni = transform.Find("SelectAni");
        UIMouseOverAni = transform.Find("MouseOverAni");

        UIDeleteSelect.gameObject.SetActive(false);
        UISelectAni.gameObject.SetActive(false);
        UIMouseOverAni.gameObject.SetActive(false);
    }

    public void Refresh(PackageLocalFoodItem packageLocalFoodData, PackagePanel uiParent)
    {
        //数据初始化
        this.packageLocalFoodData = packageLocalFoodData;
        this.packageTableFoodItem = GameManager.Instance.GetPackageFoodItemById(packageLocalFoodData.id);
        this.uiParent = uiParent;

        //数量信息
        UINumber.GetComponent<Text>().text = this.packageLocalFoodData.number.ToString();
        //是否是新获得？
        UINew.gameObject.SetActive(this.packageLocalFoodData.isNew);
        //物体图片
        Texture2D t = (Texture2D)Resources.Load(this.packageTableFoodItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
        UIIcon.GetComponent<Image>().sprite = temp;
        //刷新星级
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

    public void RefeshDeleteState()
    {
        if (this.uiParent.deleteChooseUid.Contains(this.packageLocalFoodData.uid))
        {
            this.UIDeleteSelect.gameObject.SetActive(true);
        }
        else
        {
            this.UIDeleteSelect.gameObject.SetActive(false);
        }
    }


    public void OnPointerClick(PointerEventData eventData)
    {

        UISelectAni.gameObject.SetActive(true);

        UISelectAni.GetComponent<Animator>().SetTrigger("In");

        if (this.uiParent.curMode == PackageMode.delete)
        {
            this.uiParent.AddChooseDeleteUid(this.packageLocalFoodData.uid);
        }

        if (this.packageLocalFoodData.isNew)
        {
           
            this.packageLocalFoodData.isNew = false;
            PackageLocalFoodData.Instance.SaveFoodPackage();
            // 刷新自身New图标
            UINew.gameObject.SetActive(false);
        }

        if (this.uiParent.chooseFoodUID == this.packageLocalFoodData.uid)
            return;
        
        //根据点击设置最新的uid -> 进而刷新详情界面
        this.uiParent.chooseFoodUID = this.packageLocalFoodData.uid;

        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        UIMouseOverAni.gameObject.SetActive(true);

        UIMouseOverAni.GetComponent<Animator>().SetTrigger("In");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UIMouseOverAni.GetComponent<Animator>().SetTrigger("Out");
    }
}
