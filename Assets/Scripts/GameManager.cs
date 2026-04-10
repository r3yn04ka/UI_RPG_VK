using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Characters")]
    [SerializeField] private Player player;
    private Enemy currentEnemy;

    [Header("Player UI")]
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private TextMeshProUGUI playerHPText;
    [SerializeField] private Slider playerHPSlider;
    [SerializeField] private TextMeshProUGUI playerWeaponText;
    [SerializeField] private TextMeshProUGUI shieldStatusText;

    [Header("Enemy UI")]
    [SerializeField] private TextMeshProUGUI enemyNameText;
    [SerializeField] private TextMeshProUGUI enemyHPText;
    [SerializeField] private Slider enemyHPSlider;
    [SerializeField] private TextMeshProUGUI enemyTypeText;
    [SerializeField] private Image enemyImage;      // картинка врага
    [SerializeField] private Sprite goblinSprite;   // спрайт гоблина
    [SerializeField] private Sprite trollSprite;    // спрайт тролля
    [SerializeField] private Sprite dragonSprite;   // спрайт дракона

    [Header("Action UI")]
    [SerializeField] private Button attackButton;
    [SerializeField] private Button shieldButton;
    [SerializeField] private Button swordButton;
    [SerializeField] private Button staffButton;
    [SerializeField] private Button bowButton;
    [SerializeField] private TextMeshProUGUI battleLogText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private Button restartButton;

    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject goblinPrefab;
    [SerializeField] private GameObject trollPrefab;
    [SerializeField] private GameObject dragonPrefab;

    private string _battleLog = "";
    private int _enemiesDefeated = 0;
    private bool _gameOver = false;

    void Start()
    {
        SetupUI();
        SpawnNewEnemy();
        UpdateUI();
    }

    void SetupUI()
    {
        attackButton.onClick.AddListener(PlayerAttack);
        shieldButton.onClick.AddListener(ToggleShield);
        swordButton.onClick.AddListener(() => EquipWeapon(0));
        staffButton.onClick.AddListener(() => EquipWeapon(1));
        bowButton.onClick.AddListener(() => EquipWeapon(2));
        restartButton.onClick.AddListener(RestartGame);

        gameOverText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
    }

    void SpawnNewEnemy()
    {
        if (currentEnemy != null)
        {
            Destroy(currentEnemy.gameObject);
        }

        // Выбрать тип врага И поменять картинку в зависимости от прогресса
        GameObject prefabToSpawn;
        if (_enemiesDefeated < 3)
        {
            prefabToSpawn = goblinPrefab;
            enemyImage.sprite = goblinSprite;   // картинка гоблина
        }
        else if (_enemiesDefeated < 6)
        {
            prefabToSpawn = trollPrefab;
            enemyImage.sprite = trollSprite;    // картинка тролля
        }
        else
        {
            prefabToSpawn = dragonPrefab;
            enemyImage.sprite = dragonSprite;   // картинка дракона
        }

        GameObject enemyObj = Instantiate(prefabToSpawn);
        currentEnemy = enemyObj.GetComponent<Enemy>();

        AddLog($"A wild {currentEnemy.CharacterName} appears!");
    }

    void PlayerAttack()
    {
        if (_gameOver || currentEnemy == null) return;

        int playerDamage = player.Attack();
        currentEnemy.GetHit(player.CurrentWeapon);
        AddLog($"You attack with {player.CurrentWeapon.Name} for ~{playerDamage} dmg!");

        if (!currentEnemy.IsAlive)
        {
            _enemiesDefeated++;
            AddLog($"{currentEnemy.CharacterName} defeated! ({_enemiesDefeated} kills)");
            UpdateUI();
            StartCoroutine(SpawnAfterDelay(1.5f));
            return;
        }

        EnemyAttack();
        UpdateUI();
    }

    void EnemyAttack()
    {
        if (currentEnemy == null) return;

        if (currentEnemy.IsStunned)
        {
            currentEnemy.IsStunned = false;
            AddLog($"{currentEnemy.CharacterName} is stunned and cannot attack!");
            return;
        }

        int enemyDamage = currentEnemy.Attack();
        player.GetHit(enemyDamage);
        AddLog($"{currentEnemy.CharacterName} attacks you for {enemyDamage} dmg!");

        if (!player.IsAlive)
        {
            GameOver();
        }
    }

    void ToggleShield()
    {
        if (_gameOver) return;
        player.ToggleShield();
        AddLog(player.ShieldActive ? "Shield raised! (reduces damage by 50%, may break)" : "Shield lowered.");
        UpdateUI();
    }

    void EquipWeapon(int weaponIndex)
    {
        if (_gameOver) return;
        Weapon weapon = weaponIndex switch
        {
            0 => new Sword(),
            1 => new Staff(),
            2 => new Bow(),
            _ => new Sword()
        };
        player.EquipWeapon(weapon);
        AddLog($"Equipped {weapon.Name}! (Damage: {weapon.GetBaseDamage()})");
        UpdateUI();
    }

    void UpdateUI()
    {
        playerNameText.text = player.CharacterName;
        playerHPText.text = $"HP: {player.CurrentHealth}/{player.MaxHealth}";
        playerHPSlider.maxValue = player.MaxHealth;
        playerHPSlider.value = player.CurrentHealth;
        playerWeaponText.text = $"Weapon: {player.CurrentWeapon?.Name ?? "Fists"}";
        shieldStatusText.text = player.ShieldActive ? "Shield ON" : "Shield OFF";
        shieldStatusText.color = player.ShieldActive ? Color.cyan : Color.gray;

        if (currentEnemy != null && currentEnemy.IsAlive)
        {
            enemyNameText.text = currentEnemy.CharacterName;
            enemyHPText.text = $"HP: {currentEnemy.CurrentHealth}/{currentEnemy.MaxHealth}";
            enemyHPSlider.maxValue = currentEnemy.MaxHealth;
            enemyHPSlider.value = currentEnemy.CurrentHealth;
            enemyTypeText.text = $"Type: {currentEnemy.EnemyType}";
        }

        battleLogText.text = _battleLog;
    }

    void AddLog(string message)
    {
        string[] lines = _battleLog.Split('\n');
        if (lines.Length > 8)
        {
            _battleLog = string.Join("\n", lines, lines.Length - 8, 8);
        }
        _battleLog += "\n> " + message;
    }

    void GameOver()
    {
        _gameOver = true;
        AddLog("YOU DIED! Game Over.");
        gameOverText.gameObject.SetActive(true);
        gameOverText.text = $"GAME OVER\nEnemies defeated: {_enemiesDefeated}";
        restartButton.gameObject.SetActive(true);
        attackButton.interactable = false;
        shieldButton.interactable = false;
        UpdateUI();
    }

    void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    IEnumerator SpawnAfterDelay(float delay)
    {
        attackButton.interactable = false;
        yield return new WaitForSeconds(delay);
        SpawnNewEnemy();
        attackButton.interactable = true;
        UpdateUI();
    }
}