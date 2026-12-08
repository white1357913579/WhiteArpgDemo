using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "BaseAttribute")]
public class BaseAttribute : ScriptableObject
{
    public int maxHealth;

    public int currentHealth;
}
