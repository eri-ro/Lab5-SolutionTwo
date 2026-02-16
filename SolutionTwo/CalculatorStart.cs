using UnityEngine;

public class CalculatorStart : MonoBehaviour
{
    [Header("Character Sheet")]
    public string characterName = "Name";
    [Range(1, 20)] 
    public int level = 1;
    [Range(1, 30)] 
    public int conScore = 10;

    public Races race; // from CharacterData.cs
    public Classes characterClass; // from CharacterData.cs
    public HpTraits hpTrait; // from CharacterData.cs
    public DiceBehaviors diceBehavior; // from CharacterData.cs

    public void Start()
    {
        CharacterSheet sheet; // populates charachter sheet
        sheet.characterName = characterName;
        sheet.level = level;
        sheet.conScore = conScore;
        sheet.race = race;
        sheet.characterClass = characterClass;
        sheet.hpTrait = hpTrait;
        sheet.diceBehavior = diceBehavior;

        try
        {
            HpRules calc = new HpRules(sheet); // applies our ruleset
            HpResult result = calc.Run(); // calculates the hp

            Debug.Log(
                $"[D&D HP] {sheet.characterName}: L{sheet.level} {sheet.race} {sheet.characterClass}, CON {sheet.conScore}, HP Trait: {sheet.hpTrait} ({sheet.diceBehavior}) -> " +
                $"HP={result.totalHp} (dice {result.diceHp}, con {result.conBonusHp}, race {result.raceBonusHp}, trait {result.traitBonusHp})"
            );
        }
        catch (System.Exception ex) 
        {
            // from our ruleset using Exceptions
            Debug.LogError($"[D&D HP] {ex.Message}");
        }
    }
}