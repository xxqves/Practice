namespace MindBoxTestCase
{
    public class Mage : Character
    {
        public Mage(IWeapon weapon)
        {
            Type = "Mage";
            Weapon = weapon;
            Strength = 1;
            Magic = 2;
            Health = 50;
        }
    }
}
