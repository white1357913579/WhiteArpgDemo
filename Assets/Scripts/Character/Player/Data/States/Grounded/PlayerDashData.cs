using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    [Serializable]
    public class PlayerDashData
    {
        [SerializeField][field:Range(1f, 3f)] public float SpeedModifier { get; private set; } = 2f;
        [SerializeField] public PlayerRotationData RotationData { get; private set; }
        [SerializeField][field:Range(1f, 3f)] public float TimeToBeConsideredConsecutive { get; private set; } = 1f;
        [SerializeField][field:Range(1f, 3f)] public float ConsecutiveDashesLimitAmount { get; private set; } = 2;
        [SerializeField][field:Range(1f, 3f)] public float DashLimitReachedCooldown { get; private set; } = 2f;
    }

