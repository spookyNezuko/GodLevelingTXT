using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Core
{
    public class Enemy
    {
        protected int _HP;
        protected int _maxHP;
        protected int _baseDamage;
        protected int _level;
        internal Player _player;

        public void Attack()
        {
            _player.TakeDamage(_baseDamage);
        }

        /* public void Attack(Player player)
        {
            if(_player == null) 
            {
                _player = player;
            }      
        } */

        public bool CheckDead() => _HP <= 0;
    }

    public class SmallGoblin : Enemy
    {
        public SmallGoblin(int level, Player player)
        {
            _level = level;
            _maxHP = 10 * _level;
            _HP = _maxHP;
            _baseDamage = 5 * _level;
            _player = player;
        }
    }

    public class BigGoblin : Enemy
    {
        public BigGoblin(int level, Player player)
        {
            _level = level;
            _maxHP = 25 * _level;
            _HP = _maxHP;
            _baseDamage = 5 * _level;
            _player = player;
        }
    }
}
