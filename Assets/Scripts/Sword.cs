using UnityEngine;

public class Sword : Weapon
{
    public Sword()
    {
        Damage = 20;
        Name = "Sword";
    }

    public override void ApplyEffect(Character target)
    {
        target.ArmorReduced = true;
        Debug.Log($"{Name} reduces target armor!");
    }
}
