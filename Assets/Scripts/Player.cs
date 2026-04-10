using UnityEngine;

public class Player : Character
{
    [SerializeField] private int _shieldStrength = 30;
    [SerializeField] private float _shieldBreakChance = 0.25f;

    private bool _shieldActive = false;
    private Weapon _currentWeapon;

    public bool ShieldActive
    {
        get { return _shieldActive; }
        private set { _shieldActive = value; }
    }

    public Weapon CurrentWeapon
    {
        get { return _currentWeapon; }
        set { _currentWeapon = value; } 
    }

    public int ShieldStrength
    {
        get { return _shieldStrength; }
    }

    protected override void Start()
    {
        base.Start();
        MaxHealth = 100;
        Armor = 5;
        CharacterName = "Hero";
        _currentWeapon = new Sword(); 
    }

    public override int Attack()
    {
        if (_currentWeapon == null) return base.Attack();
        return _currentWeapon.Attack(0.2f);
    }

    public override void GetHit(int damage)
    {
        if (_shieldActive)
        {
            float reduction = 0.5f;
            int reducedDamage = Mathf.RoundToInt(damage * (1f - reduction));
            Debug.Log($"Shield blocks {damage - reducedDamage} damage!");
            if (Random.value < _shieldBreakChance)
            {
                _shieldActive = false;
                Debug.Log("Shield DESTROYED!");
            }

            base.GetHit(reducedDamage);
        }
        else
        {
            base.GetHit(damage);
        }
    }

    public void ToggleShield()
    {
        _shieldActive = !_shieldActive;
        Debug.Log($"Shield {(_shieldActive ? "activated" : "deactivated")}");
    }

    public void EquipWeapon(Weapon weapon)
    {
        _currentWeapon = weapon;
        Debug.Log($"Equipped: {weapon.Name}");
    }
}
