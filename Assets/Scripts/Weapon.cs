using UnityEngine;

public abstract class Weapon
{
    private int _damage;
    private string _name;

    public int Damage
    {
        get { return _damage; } 
        protected set { _damage = value; } 
    }

    public string Name
    {
        get { return _name; }
        protected set { _name = value; }
    }

    public int GetBaseDamage()
    {
        return _damage;
    }

    public abstract void ApplyEffect(Character target);

    public virtual int Attack()
    {
        return _damage;
    }

    public virtual int Attack(float critChance)
    {
        if (Random.value < critChance)
        {
            Debug.Log($"{_name} CRITICAL HIT!");
            return _damage * 2;
        }
        return _damage;
    }
}
