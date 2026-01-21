namespace MindBoxTestCase
{
    public class Sword : IWeapon
    {
        public string Name => "Sword";

        public int BaseDamage => 4;

        public void BeforeAttack(Character attacker)
        {

        }

        public int ProcessDamage(Character attacker)
        {
            return BaseDamage + (attacker.Strength * 3);
        }
    }
}
