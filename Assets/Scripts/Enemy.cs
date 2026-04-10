using UnityEngine;
public class Enemy : Character
{
    [SerializeField] protected int _agression = 10;
    [SerializeField] private string _enemyType = "Goblin";
    public string EnemyType
    {
        get { return _enemyType; }
        protected set { _enemyType = value; }
    }

    protected override void Start()
    {
        base.Start();
        MaxHealth = 60;
        Armor = 3;
        CharacterName = _enemyType;
    }
    public override int Attack()
    {
        int damage = _agression + Random.Range(0, 8);
        Debug.Log($"{CharacterName} attacks for {damage}!");
        return damage;
    }
}
