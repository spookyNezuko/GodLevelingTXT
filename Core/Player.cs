namespace Core
{
    public class Player
    {
        string _playerName;
        int _level = 1;
        int _maximumHealthPoints = 100;
        int _HealthPoints = 100;
        bool _isDead;
        readonly public Inventory _inventory = new Inventory();

        public Player(string name)
        {
            _playerName = name;
            _isDead = false;
        }

        public int GetLevel() => _level;
        public int GetMaxHP() => _maximumHealthPoints;
        public int GetCurrentHP() => _HealthPoints;
        public float getHpPercent() => (_HealthPoints * 100 ) / _maximumHealthPoints ;

        public string HPmeter()
        {
            float percent = getHpPercent();
            
            return percent switch
            {
                >= 81 => "|█████|",
                >= 61 => "|████░|",
                >= 41 => "|███░░|",
                >= 21 => "|██░░░|",
                > 0 => "|█░░░░|",
                _ => "|░░░░░|"
            };
        }

        public void TakeDamage(int damage)
        {
            _HealthPoints -= _HealthPoints;
            if (_HealthPoints < 0) _HealthPoints = 0;
            bool isDead = CheckDead();
        }

        public bool CheckDead() => _HealthPoints <= 0; 

        
    }
}
