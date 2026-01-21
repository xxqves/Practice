namespace MindBoxTestCase
{
    public class FoolStaff : IWeapon
    {
        private readonly Random _random = new Random();

        public string Name => "Fool Staff";

        public int BaseDamage => 1;

        public void BeforeAttack(Character attacker)
        {
            if (attacker is Mage)
            {
                if (_random.Next(0, 2) == 0)
                {
                    int temp = attacker.Strength;
                    attacker.Strength = attacker.Magic;
                    attacker.Magic = temp;
                }
            }
        }

        public int ProcessDamage(Character attacker)
        {
            return BaseDamage + _random.Next(0, 11);
        }
    }
}
