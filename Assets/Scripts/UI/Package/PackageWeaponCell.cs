using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PackageWeaponCell : MonoBehaviour,IPointerClickHandler,IPointerEnterHandler,IPointerExitHandler

{
    public Transform UIIcon;
    public Transform UIHead;
    public Transform UINew;
    public Transform UISelect;
    public Transform UILevel;
    public Transform UIStars;
    public Transform UIDeleteSelect;

    public PackageLocalWeaponItem packageLocalWeaponData;
    public PackageTableItem packageTableItem;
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
        UIHead = transform.Find("Top/Head");
        UINew = transform.Find("Top/New");
        UILevel = transform.Find("Bottom/LevelText");
        UIStars = transform.Find("Bottom/Stars");
        UISelect = transform.Find("Select");
        UIDeleteSelect = transform.Find("DeleteSelect");

        UISelectAni = transform.Find("SelectAni");
        UIMouseOverAni = transform.Find("MouseOverAni");

        UIDeleteSelect.gameObject.SetActive(false);
        UISelectAni.gameObject.SetActive(false);
        UIMouseOverAni.gameObject.SetActive(false);
        UIHead.gameObject.SetActive(false);
    }

    public void Refresh(PackageLocalWeaponItem packageLocalData, PackagePanel uiParent)
    {
        Refresh(packageLocalData, uiParent, null);
    }

    public void Refresh(PackageLocalWeaponItem packageLocalData,PackagePanel uiParent, string equipWeaponUid)
    {
        //数据初始化
        this.packageLocalWeaponData = packageLocalData;
        this.packageTableItem = GameManager.Instance.GetPackageWeaponItemById(packageLocalData.id);
        this.uiParent = uiParent;

        //等级信息
        UILevel.GetComponent<Text>().text = "Lv." + this.packageLocalWeaponData.level.ToString();
        //是否是新获得？
        UINew.gameObject.SetActive(this.packageLocalWeaponData.isNew);
        //物体图片
        Texture2D t = (Texture2D)Resources.Load(this.packageTableItem.imagePath);
        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
        UIIcon.GetComponent<Image>().sprite = temp;
        //刷新星级
        RefreshStars();
        //头像显示
        bool isEquipped = !string.IsNullOrEmpty(equipWeaponUid) && equipWeaponUid == packageLocalWeaponData.uid;
        UIHead.gameObject.SetActive(isEquipped);
    }

    public void RefreshStars()
    {
        for(int i = 0;i < UIStars.childCount;i++)
        {
            Transform star = UIStars.GetChild(i);

            if(this.packageTableItem.star > i)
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
        // 获取当前装备武器UID
        string equipUid = PlayerWeaponHandler.Instance?.GetCurrentEquipWeaponUID();
        // 如果是装备中的武器，强制隐藏删除选择框
        if (equipUid == this.packageLocalWeaponData.uid)
        {
            this.UIDeleteSelect.gameObject.SetActive(false);
            return;
        }

        if (this.uiParent.deleteChooseUid.Contains(this.packageLocalWeaponData.uid))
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
            string equipUid = PlayerWeaponHandler.Instance?.GetCurrentEquipWeaponUID();
            if (equipUid == this.packageLocalWeaponData.uid)
            {
                Debug.LogWarning("无法选中已装备武器进行删除");
                return; // 直接返回，不执行勾选删除逻辑
            }

            this.uiParent.AddChooseDeleteUid(this.packageLocalWeaponData.uid);
        }

        if (this.packageLocalWeaponData.isNew)
        {
            this.packageLocalWeaponData.isNew = false;
            PackageLocalWeaponData.Instance.SaveWeaponPackage();
            // 刷新自身New图标
            UINew.gameObject.SetActive(false);
        }

        if (this.uiParent.chooseWeaponUID == this.packageLocalWeaponData.uid)
            return;
        //根据点击设置最新的uid -> 进而刷新详情界面
        this.uiParent.chooseWeaponUID = this.packageLocalWeaponData.uid;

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
