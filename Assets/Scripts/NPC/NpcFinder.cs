using UnityEngine;
using System.Linq;

public static class NpcFinder
{
    /// <summary>
    /// 根据唯一ID，在当前场景找到NPC
    /// </summary>
    public static Transform GetNpcById(string targetNpcId)
    {
        if (string.IsNullOrEmpty(targetNpcId))
            return null;

        // 查找场景所有挂载NpcIdentity的NPC
        NpcIdentity[] allNpcs = Object.FindObjectsOfType<NpcIdentity>();
        var targetNpc = allNpcs.FirstOrDefault(npc => npc.npcUniqueId == targetNpcId);

        if (targetNpc != null)
        {
            return targetNpc.transform;
        }
        Debug.LogWarning($"没有找到ID为【{targetNpcId}】的NPC！检查ID拼写是否一致");
        return null;
    }


    


}
