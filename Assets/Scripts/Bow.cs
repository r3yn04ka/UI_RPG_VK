using UnityEngine;
public class Bow : Weapon
{
    public Bow()
    {
        Damage = 18;
        Name = "Bow";
    }
    public override void ApplyEffect(Character target)
    {
        target.IsStunned = true;
        Debug.Log($"{Name} stuns the target!");
    }
    public override int Attack(float critChance)
    {
        float boostedCrit = critChance + 0.1f;
        return base.Attack(boostedCrit);
    }
}
