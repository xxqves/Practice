namespace MindBoxTestCase
{
    public abstract class Character : IDamageable
    {
        public string Type { get; protected set; } = string.Empty;

        public IWeapon? Weapon { get; set; }

        public int Strength { get; set; }

        public int Magic { get; set; }

        public int Health { get; set; }

        public bool IsAlive 
        {
            get
            {
                return Health > 0;
            } 
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0)
            {
                Health = 0;
            }
        }
    }
}
