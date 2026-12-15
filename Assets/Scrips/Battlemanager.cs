using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleManager : MonoBehaviour
{

    [SerializeField] private TMP_Text logText;
    [SerializeField] private TMP_Text roundText;


    [SerializeField] private Image playerHpFill;
    [SerializeField] private Image[] turnStars;
    [SerializeField] private GameObject rageBar;
    [SerializeField] private Image[] rageCircles;
    [SerializeField] private GameObject slotRow;
    [SerializeField] private Image[] spellSlotCircles;

    [SerializeField] private Button[] enemyButtons;
    [SerializeField] private Image[] enemyHpFills;
    [SerializeField] private TMP_Text[] enemyNameTexts;


    [SerializeField] private GameObject actionPanel;
    [SerializeField] private GameObject bonusPanel;
    [SerializeField] private GameObject reactionPanel;


    [SerializeField] private Button recklessButton;
    [SerializeField] private Button fireballButton;
    [SerializeField] private Button weakenButton;
    [SerializeField] private Button rageButton;
    [SerializeField] private Button healingButton;
    [SerializeField] private Button dodgeButton;

    private Character player = null;
    private List<Enemy> enemies = new List<Enemy>();
    private Enemy selectedEnemy = null;
    private int currentEncounter = 1;
    private const int maxEncounters = 4;
    private bool battleOver = false;
    private bool isPlayerTurn = false;
    private int currentEnemyIndex = 0;
    private bool waitingForReaction = false;
    private Enemy pendingAttacker = null;
    private int pendingRoll = 0;
    private List<string> logMessages = new List<string>();
    private const int maxLogLines = 4;

    private void Start()
    {
        SelectMagicCaster();
        UpdateUI();
    }

    private void Log(string message)
    {
        Debug.Log(message);

        logMessages.Add(message);

        if (logMessages.Count > maxLogLines)
        {
            logMessages.RemoveAt(0);
        }

        if (logText != null)
        {
            logText.text = string.Join("\n", logMessages);
        }
    }

    private void UpdateUI()
    {
        if (player == null)
        {
            return;
        }

        roundText.text = "Round " + currentEncounter;
        playerHpFill.fillAmount = (float)player.Hp / player.MaxHp;

        for (int i = 0; i < enemyButtons.Length; i++)
        {
            if (i < enemies.Count && enemies[i].IsAlive)
            {
                enemyButtons[i].gameObject.SetActive(true);
                enemyNameTexts[i].text = enemies[i].Name;
                enemyHpFills[i].fillAmount = (float)enemies[i].Hp / enemies[i].MaxHp;
            }
            else
            {
                enemyButtons[i].gameObject.SetActive(false);
            }
        }

        turnStars[0].enabled = !player.ActionUsed;
        turnStars[1].enabled = !player.BonusActionUsed;

        bool isBarbarian = player is Barbarian;
        rageBar.SetActive(isBarbarian);
        recklessButton.gameObject.SetActive(isBarbarian);
        rageButton.gameObject.SetActive(isBarbarian);

        if (player is Barbarian barbarian)
        {
            for (int i = 0; i < rageCircles.Length; i++)
            {
                rageCircles[i].enabled = i < barbarian.RageUses;
            }

            recklessButton.interactable = !player.ActionUsed;
            rageButton.interactable = !player.BonusActionUsed && barbarian.RageUses > 0 && !barbarian.IsRaging;
        }

        bool isMagicCaster = player is MagicCaster;
        slotRow.SetActive(isMagicCaster);
        fireballButton.gameObject.SetActive(isMagicCaster);
        weakenButton.gameObject.SetActive(isMagicCaster);
        healingButton.gameObject.SetActive(isMagicCaster);
        dodgeButton.gameObject.SetActive(isMagicCaster);

        if (player is MagicCaster mage)
        {
            for (int i = 0; i < spellSlotCircles.Length; i++)
            {
                spellSlotCircles[i].enabled = i < mage.SpellSlots;
            }

            fireballButton.interactable = !player.ActionUsed && mage.SpellSlots > 0;
            weakenButton.interactable = !player.BonusActionUsed && mage.SpellSlots > 0;
            healingButton.interactable = !player.BonusActionUsed && mage.SpellSlots > 0;
            dodgeButton.interactable = !player.BonusActionUsed && mage.SpellSlots > 0;
        }

        if (reactionPanel != null)
        {
            reactionPanel.SetActive(waitingForReaction);
        }
    }

    public void OpenActionMenu()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        if (actionPanel != null)
        {
            actionPanel.SetActive(true);
        }

        if (bonusPanel != null)
        {
            bonusPanel.SetActive(false);
        }

        UpdateUI();
    }

    public void OpenBonusMenu()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        if (bonusPanel != null)
        {
            bonusPanel.SetActive(true);
        }

        if (actionPanel != null)
        {
            actionPanel.SetActive(false);
        }

        UpdateUI();
    }

    public void CloseMenus()
    {
        if (actionPanel != null)
        {
            actionPanel.SetActive(false);
        }

        if (bonusPanel != null)
        {
            bonusPanel.SetActive(false);
        }
    }

    public void SelectBarbarian()
    {
        player = new Barbarian();
        Log($"Selected character: {player.Name}");
        StartEncounter();
    }

    public void SelectMagicCaster()
    {
        player = new MagicCaster();
        Log($"Selected character: {player.Name}");
        StartEncounter();
    }

    private void StartEncounter()
    {
        if (player == null || battleOver)
        {
            return;
        }

        currentEnemyIndex = 0;
        waitingForReaction = false;

        if (reactionPanel != null)
        {
            reactionPanel.SetActive(false);
        }

        pendingAttacker = null;
        pendingRoll = 0;
        player.ResetEncounter();

        Log($"Starting encounter {currentEncounter}/{maxEncounters}");
        SpawnEnemies();
        StartPlayerTurn();
    }

    private void SpawnEnemies()
    {
        enemies.Clear();

        switch (currentEncounter)
        {
            case 1:
                enemies.Add(new Enemy("Small Goblin", 10, 3, 12));
                break;

            case 2:
                enemies.Add(new Enemy("Skeleton", 15, 4, 12));
                enemies.Add(new Enemy("Goblin", 14, 3, 10));
                break;

            case 3:
                enemies.Add(new Enemy("Small Goblin", 10, 3, 12));
                enemies.Add(new Enemy("Big Goblin", 12, 6, 9));
                break;

            case 4:
                enemies.Add(new Enemy("Orc Warlord", 40, 6, 14));
                break;

            default:
                Debug.LogError($"Invalid encounter: {currentEncounter}");
                break;
        }

        foreach (Enemy enemy in enemies)
        {
            Debug.Log($"{enemy.Name} - HP: {enemy.Hp}, Damage: {enemy.Damage}, AC: {enemy.ArmorClass}");
        }
    }

    private void StartPlayerTurn()
    {
        if (battleOver || player == null || !player.IsAlive || waitingForReaction)
        {
            return;
        }

        isPlayerTurn = true;
        player.ResetTurn();

        Log($"--- {player.Name}'s Turn ---");
        Debug.Log($"HP: {player.Hp}/{player.MaxHp}");

        selectedEnemy = enemies.Find(enemy => enemy.IsAlive);

        if (selectedEnemy != null)
        {
            Log($"Selected target: {selectedEnemy.Name}");
        }

        UpdateUI();
    }

    public void SelectEnemy(int index)
    {
        if (battleOver || !isPlayerTurn || waitingForReaction)
        {
            return;
        }

        if (index < 0 || index >= enemies.Count)
        {
            Log("Invalid enemy index!");
            return;
        }

        if (!enemies[index].IsAlive)
        {
            Log($"{enemies[index].Name} is already defeated!");
            return;
        }

        selectedEnemy = enemies[index];
        Log($"Selected target: {selectedEnemy.Name}");
        UpdateUI();
    }

    private bool CanPlayerAct()
    {
        if (battleOver || !isPlayerTurn || waitingForReaction)
        {
            return false;
        }

        if (player == null || !player.IsAlive)
        {
            return false;
        }

        if (!enemies.Exists(enemy => enemy.IsAlive))
        {
            return false;
        }

        return true;
    }

    private bool HasValidTarget()
    {
        return selectedEnemy != null && selectedEnemy.IsAlive;
    }

    private void CheckSelectedEnemy()
    {
        if (HasValidTarget())
        {
            return;
        }

        selectedEnemy = enemies.Find(enemy => enemy.IsAlive);

        if (selectedEnemy != null)
        {
            Log($"Selected target: {selectedEnemy.Name}");
        }
        else
        {
            CompleteEncounter();
        }
    }

    private void CompleteEncounter()
    {
        isPlayerTurn = false;
        Log($"Encounter {currentEncounter}/{maxEncounters} completed!");

        if (currentEncounter >= maxEncounters)
        {
            battleOver = true;
            Log("Victory! You defeated the Orc Warlord!");
            UpdateUI();
            return;
        }

        currentEncounter++;
        StartEncounter();
    }

    public void OnAttackButton()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        if (!HasValidTarget())
        {
            Log("No valid enemy selected!");
            return;
        }

        string result = player.Attack(selectedEnemy);
        Log(result);
        Debug.Log($"{selectedEnemy.Name} HP: {selectedEnemy.Hp}/{selectedEnemy.MaxHp}");

        CheckSelectedEnemy();
        CloseMenus();
        UpdateUI();
    }

    public void OnSkillButton()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        if (player is MagicCaster && !HasValidTarget())
        {
            Log("No valid enemy selected!");
            return;
        }

        string result = player.UseSkill(selectedEnemy);
        Log(result);
        CloseMenus();
        UpdateUI();
    }

    public void OnRecklessButton()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        if (!HasValidTarget())
        {
            Log("No valid enemy selected!");
            return;
        }

        if (player is Barbarian barbarian)
        {
            string result = barbarian.RecklessAttack(selectedEnemy);
            Log(result);
            Debug.Log($"{selectedEnemy.Name} HP: {selectedEnemy.Hp}/{selectedEnemy.MaxHp}");
            CheckSelectedEnemy();
        }

        CloseMenus();
        UpdateUI();
    }

    public void OnFireballButton()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        if (!HasValidTarget())
        {
            Log("No valid enemy selected!");
            return;
        }

        if (player is MagicCaster magicCaster)
        {
            string result = magicCaster.Fireball(selectedEnemy);
            Log(result);
            Debug.Log($"{selectedEnemy.Name} HP: {selectedEnemy.Hp}/{selectedEnemy.MaxHp}");
            CheckSelectedEnemy();
        }

        CloseMenus();
        UpdateUI();
    }

    public void OnHealingButton()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        if (player is MagicCaster magicCaster)
        {
            string result = magicCaster.HealingWord();
            Log(result);
        }

        CloseMenus();
        UpdateUI();
    }

    public void OnDodgeButton()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        if (player is MagicCaster magicCaster)
        {
            string result = magicCaster.SwiftDodge();
            Log(result);
        }

        CloseMenus();
        UpdateUI();
    }

    public void OnEndTurnButton()
    {
        if (!CanPlayerAct())
        {
            return;
        }

        CloseMenus();
        isPlayerTurn = false;
        currentEnemyIndex = 0;

        Log("--- Enemy Turn ---");
        EnemyTurn();
        UpdateUI();
    }

    private void EnemyTurn()
    {
        if (battleOver || waitingForReaction || player == null)
        {
            return;
        }

        if (currentEnemyIndex >= enemies.Count)
        {
            StartPlayerTurn();
            return;
        }

        Enemy currentEnemy = enemies[currentEnemyIndex];

        if (!currentEnemy.IsAlive)
        {
            NextEnemy();
            return;
        }

        pendingAttacker = currentEnemy;
        pendingRoll = currentEnemy.RollAgainst(player);

        if (pendingRoll < player.ArmorClass)
        {
            Log($"{currentEnemy.Name} missed {player.Name}.");
            NextEnemy();
            return;
        }

        if (player is MagicCaster magicCaster && magicCaster.CanUseShield(pendingRoll))
        {
            waitingForReaction = true;

            if (reactionPanel != null)
            {
                reactionPanel.SetActive(true);
            }

            Log($"{currentEnemy.Name} rolled {pendingRoll}. Cast Shield?");
            return;
        }

        ApplyEnemyDamage();
    }

    private void ApplyEnemyDamage()
    {
        if (pendingAttacker == null || player == null)
        {
            return;
        }

        player.TakeDamage(pendingAttacker.Damage);
        Log($"{pendingAttacker.Name} hit {player.Name} for {pendingAttacker.Damage}.");
        Debug.Log($"{player.Name} HP: {player.Hp}/{player.MaxHp}");

        if (!player.IsAlive)
        {
            battleOver = true;
            Log("Game Over!");
            return;
        }

        if (player is Barbarian barbarian && !barbarian.ReactionUsed)
        {
            waitingForReaction = true;

            if (reactionPanel != null)
            {
                reactionPanel.SetActive(true);
            }

            Log($"Retaliate against {pendingAttacker.Name}?");
            return;
        }

        NextEnemy();
    }

    public void ResolveReaction(bool accept)
    {
        if (!waitingForReaction || battleOver || player == null || pendingAttacker == null)
        {
            return;
        }

        waitingForReaction = false;

        if (reactionPanel != null)
        {
            reactionPanel.SetActive(false);
        }

        if (player is MagicCaster magicCaster)
        {
            if (accept && magicCaster.TryCastShield(pendingRoll))
            {
                Log($"{magicCaster.Name} cast Shield and blocked {pendingAttacker.Name}!");
                NextEnemy();
            }
            else
            {
                ApplyEnemyDamage();
            }
        }
        else if (player is Barbarian barbarian)
        {
            if (accept)
            {
                string result = barbarian.Retaliate(pendingAttacker);
                Log(result);
                Debug.Log($"{pendingAttacker.Name} HP: {pendingAttacker.Hp}/{pendingAttacker.MaxHp}");

                if (!enemies.Exists(enemy => enemy.IsAlive))
                {
                    CompleteEncounter();
                    UpdateUI();
                    return;
                }

                if (!HasValidTarget())
                {
                    selectedEnemy = enemies.Find(enemy => enemy.IsAlive);

                    if (selectedEnemy != null)
                    {
                        Log($"Selected target: {selectedEnemy.Name}");
                    }
                }

                NextEnemy();
            }
            else
            {
                NextEnemy();
            }
        }

        UpdateUI();
    }

    private void NextEnemy()
    {
        currentEnemyIndex++;
        EnemyTurn();
    }
}