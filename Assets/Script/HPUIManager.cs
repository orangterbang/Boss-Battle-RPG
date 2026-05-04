using UnityEngine;
using TMPro;

public class HPUIManager : MonoBehaviour
{
    public GameObject character;
    private CharacterManager characterManager;
    public TMP_Text hpText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterManager = character.GetComponent<CharacterManager>();
        hpText = this.GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        hpText.text = characterManager.characterStats.characterName + " : " + 
                    characterManager.currentHealth + "/" + characterManager.characterStats.characterHealthMax;
    }
}
