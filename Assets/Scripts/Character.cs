using UnityEngine;
public class Character : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _currentHealth;
    [SerializeField] private string _characterName = "Character";
    [SerializeField] private int _armor = 5;

    private bool _armorReduced = false;
    private bool _isStunned = false;
    public int MaxHealth
    {
        get { return _maxHealth; }
        protected set { _maxHealth = value; }
    }

    public int CurrentHealth
    {
        get { return _currentHealth; }
        protected set { _currentHealth = Mathf.Clamp(value, 0, _maxHealth); }
    }

    public string CharacterName
    {
        get { return _characterName; }
        protected set { _characterName = value; }
    }

    public int Armor
    {
        get { return _armor; }
        protected set { _armor = value; }
    }
    public bool ArmorReduced
    {
        get { return _armorReduced; }
        set { _armorReduced = value; }
    }

    public bool IsStunned
    {
        get { return _isStunned; }
        set { _isStunned = value; }
    }

    public bool IsAlive => _currentHealth > 0;

    protected virtual void Start()
    {
        _currentHealth = _maxHealth;
    }
    public virtual void GetHit(int damage)
    {
        int actualArmor = _armorReduced ? 0 : _armor;
        int finalDamage = Mathf.Max(0, damage - actualArmor);
        _armorReduced = false;
        CurrentHealth -= finalDamage;
        Debug.Log($"{_characterName} took {finalDamage} damage! HP: {_currentHealth}/{_maxHealth}");
    }
    public virtual void GetHit(Weapon weapon)
    {
        int weaponDamage = weapon.Attack(0.15f);
        weapon.ApplyEffect(this);
        GetHit(weaponDamage);
    }
    public void Heal(int amount)
    {
        CurrentHealth += amount;
        Debug.Log($"{_characterName} healed {amount} HP! HP: {_currentHealth}/{_maxHealth}");
    }
    public virtual int Attack()
    {
        return 10; 
    }
}
