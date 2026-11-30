using System;
using System.Collections.Generic;
using System.Text;

namespace Core
{
    internal class SingleEnemyEncounter
    {
        Player _player;
        Enemy _enemy;

        public SingleEnemyEncounter(Player player)
        {
            _player = player;
        }

        void CreateEnemy() //make this random later on
        {
            _enemy = new SmallGoblin(1, _player);
            StartFight();
        }

        void StartFight()
        {
            CreateEnemy();
            bool fighting = true;
            
            while (fighting)
            {
                if (_player.CheckDead() || _enemy.CheckDead())
                {
                    fighting = false;
                    break;
                }

                CombatSystem cs = new CombatSystem(_enemy, _player);
            }
        }
        
    }
}
