using UnityEngine;

public class Staff : Weapon
{
    public Staff()
    {
        Damage = 15;
        Name = "Magic Staff";
    }

    public override void ApplyEffect(Character target)
    {
        int healAmount = 5;
        target.Heal(healAmount);
        Debug.Log($"{Name} heals player for {healAmount} HP!");
    }

    public override int Attack()
    {
        int magicDamage = Damage + Random.Range(0, 10);
        Debug.Log($"{Name} magic attack: {magicDamage}");
        return magicDamage;
    }
}
