using System;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    [Header("Opponent")]
    public GameObject opponentCharacter;
    protected CharacterManager opponent;

    [Header("Statistic")]
    public CharacterStatsInfo characterStats;
    public float currentHealth;
    protected float currentDefense;
    protected CombatType currentAction;

    [Header("String Output")]
    public String combatActionOutput{get; protected set;}

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        opponent = opponentCharacter.GetComponent<CharacterManager>();

        currentHealth = characterStats.characterHealthMax;
        currentDefense = characterStats.characterBaseDefense;
        currentAction = CombatType.Empty;
    }

    public bool IsCharacterDead() => currentHealth <=0;

    public virtual void OnCharacterCombatAction(CombatType action)
    {
        
    }

    public void TakeDamage(float damage)
    {
        float totalDamage = damage - currentDefense;
        if(totalDamage < 10f)
        {
            totalDamage = 5f;
        }
        currentHealth = currentHealth - totalDamage;

        if(currentDefense <= characterStats.characterBaseDefense + 5f)
        {
            currentDefense = 0;
        }
        else
        {
           currentDefense = characterStats.characterBaseDefense; 
        }
    }
}
