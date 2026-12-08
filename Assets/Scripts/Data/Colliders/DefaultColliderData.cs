using System;
using UnityEngine;


    [Serializable]
    public class DefaultColliderData
    {
        [field: SerializeField] public float Height { get; private set; } = 1.44f;
        [field: SerializeField] public float CenterY { get; private set; } = 0.72f;
        [field: SerializeField] public float Radius { get; private set; } = 0.15f;
    }

