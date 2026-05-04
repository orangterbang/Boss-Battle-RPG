using UnityEngine;

public class PlayerManager : CharacterManager
{
    float damageBoost = 0f;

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
        float totalDamage = characterStats.characterBaseDamage + bonusDamage + (characterStats.characterBaseDamage * damageBoost);

        opponent.TakeDamage(totalDamage);

        Debug.Log("Player Attack with total damage of " + totalDamage);
        combatActionOutput = "Player Attack with total damage of " + totalDamage;
    }

    void Defend()
    {
        float defenseBoost = UnityEngine.Random.Range(1,100);

        currentDefense += defenseBoost;

        if(UnityEngine.Random.Range(0,5) == 0)
        {
            damageBoost = 0.6f;

            Debug.Log("Player Defend thus increasing current defense to " + currentDefense + "! Player will also have a damage boost for the next attack");
            combatActionOutput = "Player Defend thus increasing current defense to " + 
                                currentDefense + "! Player will also have a damage boost for the next attack";
        }
        else
        {
            damageBoost = 0f;

            Debug.Log("Player Defend thus increasing current defense to " + currentDefense);
            combatActionOutput = "Player Defend thus increasing current defense to " + currentDefense;
        }

        
    }

    void Heal()
    {
        float healBoost = UnityEngine.Random.Range(35, 150);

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

        Debug.Log("Player Heal with health amount of " + healBoost);
        combatActionOutput = "Player Heal with health amount of " + healBoost;
    }
}
