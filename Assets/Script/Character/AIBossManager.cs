using UnityEngine;

public class AIBossManager : CharacterManager
{
    public override void OnCharacterCombatAction(CombatType action)
    {
        switch (action)
        {
            case CombatType.Attack:
                Attack();
                break;
            case CombatType.Defend:
                Defend();
                break;
            case CombatType.Heal:
                Heal();
                break;
            default:
                break;
        }
    }
    void Attack()
    {
        float bonusDamage = UnityEngine.Random.Range(1,100);
        float totalDamage = characterStats.characterBaseDamage + bonusDamage;

        opponent.TakeDamage(totalDamage);

        Debug.Log("Boss Attack with total damage of " + totalDamage);
        combatActionOutput = "Boss Attack with total damage of " + totalDamage;
    }

    void Defend()
    {
        float defenseBoost = UnityEngine.Random.Range(1,100);

        currentDefense += defenseBoost;

        Debug.Log("Boss Defend thus increasing current defense to " + currentDefense);
        combatActionOutput = "Boss Defend thus increasing current defense to " + currentDefense;
    }

    void Heal()
    {
        float healBoost = UnityEngine.Random.Range(40, 130);

        if(currentHealth + healBoost >= characterStats.characterHealthMax)
        {
            currentHealth = characterStats.characterHealthMax;
        }
        else if(currentHealth == characterStats.characterHealthMax)
        {
            return;
        }
        else
        {
            currentHealth += healBoost;
        }

        Debug.Log("Boss Heal with health amount of " + healBoost);
        combatActionOutput = "Boss Heal with health amount of " + healBoost;
    }

    public CombatType ChooseBestAction()
    {
        float attackScore = CalculateAttackScore();
        float defendScore = CalculateDefendScore();
        float healScore = CalculateHealScore();

        float highestScore = attackScore;
        CombatType bestAction = CombatType.Attack;

        if(defendScore > highestScore)
        {
            highestScore = defendScore;
            bestAction = CombatType.Defend;
        }
        if(healScore > highestScore)
        {
            highestScore = healScore;
            bestAction = CombatType.Heal;
        }

        return bestAction;
    }

    float CalculateAttackScore()
    {
        float playerHPPercent = opponent.currentHealth / opponent.characterStats.characterHealthMax * 100f;

        float baseScore = 50f + (100f - playerHPPercent);

        return baseScore + UnityEngine.Random.Range(-17.5f,5f);
    }

    float CalculateDefendScore()
    {
        float bossHPPercent = (float)currentHealth / characterStats.characterHealthMax * 100f;
        float baseScore = 30f;

        if(bossHPPercent < 65f)
        {
            baseScore += 40f;
        }
        else
        {
            baseScore += 0;
        }

        if(currentDefense == 0)
        {
            baseScore += 15f; 
        }

        return baseScore + UnityEngine.Random.Range(-5f,5f);
    }

    float CalculateHealScore()
    {
        float bossHPPercent = (float)currentHealth / characterStats.characterHealthMax * 100f;
        float baseScore = 20f;

        if(bossHPPercent < 45f)
        {
            baseScore += 55f;
        }
        else if(bossHPPercent < 5f)
        {
            baseScore += 125f;
        }
        else
        {
            baseScore += -10f;
        }

        return baseScore + UnityEngine.Random.Range(-5f,5f);
    }
}
