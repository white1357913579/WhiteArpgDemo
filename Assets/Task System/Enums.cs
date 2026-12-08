public enum EnemyType//敌人类型
{
   
}

public enum TaskType//任务类型
{
    //无属性、歼灭、搜集、存活、
    Default,exterminate , collect, survival


}

// 新增：奖励类型
public enum RewardType
{
    Gold,       // 金币
    Weapon,     // 武器
    Food        // 食物
}

// 通用奖励项结构
[System.Serializable]
public class TaskRewardItem
{
    public RewardType rewardType;
    // 金币专用数量
    public int goldCount;
    // 武器/食物配置ID（对应背包表id）
    public int itemTableId;
    // 道具数量（武器一般1，食物可多）
    public int itemCount;
}

public enum CollectItemType
{
    Food,
    Weapon
}