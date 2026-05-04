using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterStats", menuName = "Asset/CharacterStats")]
public class CharacterStatsInfo : ScriptableObject
{
    public String characterName;
    public float characterHealthMax;
    public float characterBaseDamage;
    public float characterBaseDefense;
}
