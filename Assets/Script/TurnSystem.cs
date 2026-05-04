using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;


public class TurnSystem : MonoBehaviour
{
    public static TurnSystem Instance{ get; private set; }

    public TurnState currentTurn;
    public CombatType currentCombatType;
    public PlayerManager player;
    public AIBossManager bossAI;
    public TMP_Text combatOutputText;
    public GameObject ReplayUI;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ReplayUI.SetActive(false);
        currentTurn = TurnState.PlayerTurn;
        combatOutputText.text = "Player's turn";
    }

    // Update is called once per frame
    void Update()
    {
        if(player.IsCharacterDead() || bossAI.IsCharacterDead())
        {
            currentTurn = TurnState.None;

            if (bossAI.IsCharacterDead())
            {
                combatOutputText.text = "Player Win!";
            }
            else
            {
                combatOutputText.text = "Boss Win!";
            }

            ReplayUI.SetActive(true);
        }
    }

    public void OnPlayerAction(CombatType type)
    {
        if(currentTurn != TurnState.PlayerTurn) return;

        currentTurn = TurnState.Busy;

        //Do action
        player.OnCharacterCombatAction(type);

        combatOutputText.text = player.combatActionOutput;

        StartCoroutine(EndPlayerTurn());
    }

    //Player Button Handler
    public void PlayerAttack()
    {
        OnPlayerAction(CombatType.Attack);
    }

    public void PlayerDefend()
    {
        OnPlayerAction(CombatType.Defend);
    }

    public void PlayerHeal()
    {
        OnPlayerAction(CombatType.Heal);
    }

    IEnumerator EndPlayerTurn()
    {
        yield return new WaitForSeconds(1f);

        if (!bossAI.IsCharacterDead())
        {
            currentTurn = TurnState.BossTurn;

            combatOutputText.text = "Boss's turn";

            StartCoroutine(BossTurn());
        }
    }

    IEnumerator BossTurn()
    {
        currentTurn = TurnState.Busy;

        yield return new WaitForSeconds(1f);

        CombatType bossAction = bossAI.ChooseBestAction();
        bossAI.OnCharacterCombatAction(bossAction);
        combatOutputText.text = bossAI.combatActionOutput;

        yield return new WaitForSeconds(1f);

        currentTurn = TurnState.PlayerTurn;
    }
}
