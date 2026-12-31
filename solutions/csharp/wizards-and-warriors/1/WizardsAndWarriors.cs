abstract class Character
{

    private string _characterType;
    protected Character(string characterType)
    {
        _characterType = characterType;
    }

    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable() => false;

    public override string ToString() => $"Character is a {_characterType}";
}

class Warrior : Character
{
    public Warrior() : base(nameof(Warrior))
    {
    }

    public override int DamagePoints(Character target)
    {
       if(target.Vulnerable())
       {
           return 10;
       }
       return 6;
    }
}

class Wizard : Character
{
    private bool _spellPrepared;
    public Wizard() : base(nameof(Wizard))
    {
    }

    public override int DamagePoints(Character target)
    {
        if(_spellPrepared)
        {
            return 12;
        }
        return 3;
    }

    public override bool Vulnerable() => !_spellPrepared;

    public void PrepareSpell() => _spellPrepared = true;

}
