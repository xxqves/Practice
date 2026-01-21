namespace MindBoxTestCase
{
    public interface IWeapon
    {
        string Name { get; }

        int BaseDamage { get; }

        int ProcessDamage(Character attacker);

        void BeforeAttack(Character attacker);
    }
}
