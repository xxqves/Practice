namespace MindBoxTestCase
{
    public class GameEngine
    {
        public void InflictDamage(Character attacker, Character target)
        {
            if (!attacker.IsAlive || !target.IsAlive)
                return;

            attacker.Weapon!.BeforeAttack(attacker);
            int damage = attacker.Weapon.ProcessDamage(attacker);
            target.TakeDamage(damage);

            Console.WriteLine($"{attacker.Type} дамажит {target.Type} с помощью {attacker.Weapon.Name} с {damage} урона. {target.Type} оставшееся здоровье: {target.Health}");
        }
    }
}
