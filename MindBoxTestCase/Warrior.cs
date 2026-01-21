namespace MindBoxTestCase
{
    public class Warrior : Character
    {
        public Warrior(IWeapon weapon)
        {
            Type = "Warrior";
            Weapon = weapon;
            Strength = 5;
            Magic = 0;
            Health = 100;
        }
    }
}
