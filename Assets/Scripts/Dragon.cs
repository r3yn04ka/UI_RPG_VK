using UnityEngine;
public class Dragon : Enemy
{
    private int _fireBreathCooldown = 0;

    protected override void Start()
    {
        base.Start();
        MaxHealth = 200;
        Armor = 12;
        CharacterName = "Dragon";
        EnemyType = "Dragon";
        _agression = 25;
    }
    public override int Attack()
    {
        _fireBreathCooldown--;

        if (_fireBreathCooldown <= 0)
        {
            _fireBreathCooldown = 3; 
            int fireDamage = _agression * 2;
            Debug.Log($"Dragon breathes FIRE for {fireDamage}!");
            return fireDamage;
        }

        return base.Attack();
    }
}
