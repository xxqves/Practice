namespace MindBoxTestCase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var engine = new GameEngine();

            var sword = new Sword();
            var magicStaff = new MagicStaff();
            var foolStaff = new FoolStaff();

            var warrior = new Warrior(sword);
            var mage = new Mage(magicStaff);            

            engine.InflictDamage(warrior, mage);

            engine.InflictDamage(mage, warrior);

            mage.Weapon = foolStaff;
            engine.InflictDamage(mage, warrior);
        }
    }
}
