namespace MindBoxTestCase
{
    public class MagicStaff : IWeapon
    {
        public string Name => "Magic Staff";

        public int BaseDamage => 10;

        public void BeforeAttack(Character attacker)
        {

        }

        public int ProcessDamage(Character attacker)
        {
            return BaseDamage + (attacker.Magic * 2 + 2);
        }
    }
}
