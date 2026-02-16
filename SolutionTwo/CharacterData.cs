using System;

public enum Races // all races availalbe to player
{
    Aasimar,
    Dragonborn,
    Dwarf,
    Elf,
    Gnome,
    Goliath,
    Halfling,
    Human,
    Orc,
    Tiefling
}

public enum Classes // all classes available to player
{
    Artificer,
    Barbarian,
    Bard,
    Cleric,
    Druid,
    Fighter,
    Monk,
    Ranger,
    Rogue,
    Paladin,
    Sorcerer,
    Wizard,
    Warlock
}

public enum HpTraits // all traits that modify hp
{
    None,
    Stout,
    Tough
}

public enum DiceBehaviors // if the dice will be average value or each rolled randomly
{
    Averaged,
    Random
}

public struct CharacterSheet // collects all character data together
{
    public string characterName;
    public int level;        // 1..20
    public int conScore;     // 1..30
    public Races race;
    public Classes characterClass;
    public HpTraits hpTrait;
    public DiceBehaviors diceBehavior;
}

public struct HpResult // collects all hp data together
{
    public int totalHp;
    public int diceHp;
    public int conBonusHp;
    public int raceBonusHp;
    public int traitBonusHp;
}
