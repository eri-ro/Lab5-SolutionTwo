using System;

public class HpRules : HpCalculator
{
    public HpRules(CharacterSheet sheet) : base(sheet) { }

    public override void Validate(CharacterSheet sheet)
    {
        // learned about Exceptions, so exciting!
        if (sheet.level < 1 || sheet.level > 20)
            throw new ArgumentException("Level must be between 1 and 20.");

        if (sheet.conScore < 1 || sheet.conScore > 30)
            throw new ArgumentException("CON score must be between 1 and 30.");
    }

    public override int GetHitDie(Classes cls)
    {   // felt like a switch would be more efficient
        switch (cls)
        {
            case Classes.Barbarian:
                return 12;

            case Classes.Fighter:
            case Classes.Paladin:
            case Classes.Ranger:
                return 10;

            case Classes.Sorcerer:
            case Classes.Wizard:
                return 6;

            default:
                return 8; // d8 classes
        }
    }

    public override int GetRaceBonus(Races race)
    {
        switch (race)
        {
            case Races.Dwarf:
                return 2;

            case Races.Goliath:
            case Races.Orc:
                return 1;

            default:
                return 0;
        }
    }

    public override int GetTraitBonus(HpTraits trait)
    {
        switch (trait)
        {
            case HpTraits.Stout:
                return 1;

            case HpTraits.Tough:
                return 2;

            default:
                return 0;
        }
    }
}