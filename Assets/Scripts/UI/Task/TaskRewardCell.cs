using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TaskRewardCell : MonoBehaviour
{
    public Transform UIIcon;

    public Transform UINum;

    private void Awake()
    {
        InitUIName();
    }

    private void InitUIName()
    {
        UIIcon = transform.Find("Icon");
        UINum = transform.Find("Num");
        
    }

    public void Refresh(TaskRewardItem reward)
    {
        

        switch (reward.rewardType)
        {
           
            case RewardType.Gold:
                {   //金币图片
                    Texture2D t = (Texture2D)Resources.Load("Image/UI/Icon/摩拉");
                    Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
                    UIIcon.GetComponent<Image>().sprite = temp;
                    //金币数量
                    UINum.GetComponent<Text>().text = reward.goldCount.ToString();
                    break;
                }
            case RewardType.Weapon:
                {
                    //武器图片
                    var weaponTab = GameManager.Instance.GetPackageWeaponItemById(reward.itemTableId);
                    Texture2D t = (Texture2D)Resources.Load(weaponTab.imagePath);
                    Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
                    UIIcon.GetComponent<Image>().sprite = temp;
                    //武器数量
                    UINum.GetComponent<Text>().text = reward.itemCount.ToString();
                    break;
                }
            case RewardType.Food:
                {
                    //食物图片
                    var foodTab = GameManager.Instance.GetPackageFoodItemById(reward.itemTableId);
                    Texture2D t = (Texture2D)Resources.Load(foodTab.imagePath);
                    Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0, 0));
                    UIIcon.GetComponent<Image>().sprite = temp;
                    //武器数量
                    UINum.GetComponent<Text>().text = reward.itemCount.ToString();
                }
                break;
        }
    }
}
