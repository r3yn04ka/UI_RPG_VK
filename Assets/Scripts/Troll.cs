using UnityEngine;

public class Troll : Enemy
{
    private bool _canRegenerate = true;

    protected override void Start()
    {
        base.Start();
        MaxHealth = 120;
        Armor = 8;
        CharacterName = "Troll";
        EnemyType = "Troll";
        _agression = 18;
    }

    public override int Attack()
    {
        int damage = _agression + Random.Range(5, 15);
        Debug.Log($"Troll SMASHES for {damage}!");
        return damage;
    }

    public override void GetHit(int damage)
    {
        base.GetHit(damage);

        if (IsAlive && _canRegenerate)
        {
            Heal(5);
            Debug.Log("Troll regenerates 5 HP!");
        }
    }
}
