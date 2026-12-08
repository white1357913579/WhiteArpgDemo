using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    private static UIManager _instance;

    private Transform _uiRoot;

    public Dictionary<string,string> pathDict;

    public Dictionary<string, GameObject> prefabDict;

    public Dictionary<string, BasePanel> panelDict;
    public static UIManager Instance
    {
        get
        {
            if(_instance == null)

            {
                _instance = new UIManager();
            }

            return _instance;
        }
    }

    

    public Transform UIRoot
    {
        get  
        {
            if(_uiRoot == null)
            {
                if (GameObject.Find("UIPanel Canvas"))
                {
                    _uiRoot = GameObject.Find("UIPanel Canvas").transform;
                }
                else
                {
                    _uiRoot = new GameObject("UIPanel Canvas").transform;
                }
            }
            
            return _uiRoot;
        }
    }

    private UIManager()
    {
        InitDicts();
    }

    private void InitDicts()
    {
        prefabDict = new Dictionary<string, GameObject>();

        panelDict = new Dictionary<string, BasePanel>();

        pathDict = new Dictionary<string, string>()
        {
            {UIConst.PackagePanel,"Package/PackagePanel"},
            {UIConst.ShopPanel,"Shop/ShopPanel" },
            {UIConst.TaskPanel,"Task/TaskPanel" }
        };
    }


   //打开界面
   public BasePanel OpenPanel(string name)
   {
        BasePanel panel = null;
        //检查是否已打开
        if(panelDict.TryGetValue(name,out panel))
        {
            Debug.LogError("界面已打开：" + name);

            return null;
        }

        //检查路径是否有配置
        string path = "";

        if(!pathDict.TryGetValue(name,out path))
        {
            Debug.LogError("界面名称错误,或者未配置路径：" + name);
            return null;
        }

        //使用缓存的预制件
        GameObject panelPrefab = null;
        if(!prefabDict.TryGetValue(name, out  panelPrefab))
        {
            string realPath = "Prefabs/Panel/" + path;

            panelPrefab = Resources.Load<GameObject>(realPath);

            prefabDict.Add(name, panelPrefab);
        }

        //打开界面
        GameObject panelObject = GameObject.Instantiate(panelPrefab, UIRoot, false);
      
        panel = panelObject.GetComponent<BasePanel>();
        panelDict.Add(name, panel);
        panel.OpenPanel(name);

        return panel;   
    }

    //关闭界面
    public bool ClosePanel(string name)
    {
        BasePanel panel = null;
        if(!panelDict.TryGetValue(name,out panel))
        {
            Debug.LogError("界面未打开: " + name);

            return false;
        }

        panel.ClosePanel();
        return true;
    }

}
public class UIConst
{
    public const string PackagePanel = "PackagePanel";

    public const string ShopPanel = "ShopPanel";

    public const string TaskPanel = "TaskPanel";
}
