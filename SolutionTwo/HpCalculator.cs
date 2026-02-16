using System;

public abstract class HpCalculator
{
    public CharacterSheet sheet;

    System.Random rng = new System.Random();

    public HpCalculator(CharacterSheet sheet)
    {
        this.sheet = sheet;
    }

    public HpResult Run()
    {
        Validate(sheet); // error checks sheet

        int hitDie = GetHitDie(sheet.characterClass);
        int diceHp = CalculateDiceHp(sheet.level, hitDie, sheet.diceBehavior); // total hp gained fromn dice

        int conMod = CalculateConModifier(sheet.conScore);
        int conBonusHp = conMod * sheet.level; // total hp gained from con

        int raceBonus = GetRaceBonus(sheet.race);
        int raceBonusHp = raceBonus * sheet.level; // total hp gained from race

        int traitBonus = GetTraitBonus(sheet.hpTrait);
        int traitBonusHp = traitBonus * sheet.level; // total hp gained from trait

        int total = diceHp + conBonusHp + raceBonusHp + traitBonusHp;
        if (total < 1) total = 1; // catch for low con scores

        HpResult result; // populates results strut
        result.totalHp = total;
        result.diceHp = diceHp;
        result.conBonusHp = conBonusHp;
        result.raceBonusHp = raceBonusHp;
        result.traitBonusHp = traitBonusHp;

        return result;
    }

    public abstract void Validate(CharacterSheet sheet);  //defined in child
    public abstract int GetHitDie(Classes cls); //defined in child
    public abstract int GetRaceBonus(Races race); //defined in child
    public abstract int GetTraitBonus(HpTraits trait); //defined in child

    public int CalculateDiceHp(int level, int hitDie, DiceBehaviors behavior)
    {
        if (behavior == DiceBehaviors.Averaged)
        {
            // Average of dN: (N + 1) / 2. Using level * (N+1)/2 to truncate after multiplying die and level. doesn't penalize players as much.
            return level * (hitDie + 1) / 2;
        }

        int total = 0;
        for (int i = 0; i < level; i++)
        {
            total += RollDie(hitDie);
        }
        return total;
    }

    public int CalculateConModifier(int conScore)
    {
        // formula for calculating con modifier
        return (conScore / 2) - 5;
    }

    public int RollDie(int sides)
    {
        // random int [1 to N+1)
        return rng.Next(1, sides + 1);
    }
}