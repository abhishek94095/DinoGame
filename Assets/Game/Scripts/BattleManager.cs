using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BattleManager : Singleton<BattleManager>
{
    [Header("Prefabs")]
    [SerializeField] private Dinosaur dinosaurPrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] playerSpawnPoints;
    [SerializeField] private Transform[] enemySpawnPoints;

    [Header("Database")]
    [SerializeField] private DinosaurDatabase dinosaurDatabase;

    [Header("Settings")]
    [SerializeField] private float turnDelay = 1f;

    private Team playerTeam;
    private Team enemyTeam;

    private TurnManager turnManager;
    private AttackSystem attackSystem;
    private TargetSelector targetSelector;

    private Dinosaur selectedAttacker;
    private bool waitingForTarget;
    private bool isBattleActive;

    public void StartGame()
    {
        if (isBattleActive)
            return;

        StartCoinFlip();
    }

    private void StartCoinFlip()
    {
        CoinFlipPopup coinFlipPopup = UIManager.Instance.GetPopup<CoinFlipPopup>();

        if (coinFlipPopup != null)
        {
            coinFlipPopup.Setup(OnCoinFlipResult);
            coinFlipPopup.ShowWithAnimation();
        }
    }

    private void OnCoinFlipResult(bool playerWon)
    {
        ChooseDinosaurPopup popup = UIManager.Instance.GetPopup<ChooseDinosaurPopup>();

        if (popup != null)
        {
            popup.Setup(dinosaurDatabase.dinosaurs, OnPlayerSelectionComplete);
            popup.ShowWithAnimation();
        }
    }

    private void OnPlayerSelectionComplete(List<DinosaurData> playerSelection)
    {
        List<DinosaurData> enemySelection = dinosaurDatabase.dinosaurs
            .OrderBy(x => Random.value)
            .Take(playerSelection.Count)
            .ToList();

        StartBattle(playerSelection, enemySelection);
    }

    public void StartBattle(List<DinosaurData> playerSelection, List<DinosaurData> enemySelection)
    {
        if (isBattleActive)
            return;

        playerTeam = new Team();
        enemyTeam = new Team();

        attackSystem = new AttackSystem();
        targetSelector = new TargetSelector();
        turnManager = new TurnManager();

        SpawnTeam(playerSelection, playerSpawnPoints, playerTeam);
        SpawnTeam(enemySelection, enemySpawnPoints, enemyTeam);

        List<Dinosaur> allDinosaurs = new List<Dinosaur>();
        allDinosaurs.AddRange(playerTeam.Dinosaurs);
        allDinosaurs.AddRange(enemyTeam.Dinosaurs);

        turnManager.Initialize(allDinosaurs);

        isBattleActive = true;

        StartCoroutine(BattleLoop());
    }

    private void SpawnTeam(List<DinosaurData> dataList, Transform[] spawnPoints, Team team)
    {
        for (int i = 0; i < dataList.Count; i++)
        {
            if (i >= spawnPoints.Length)
                break;

            Dinosaur dino = Instantiate(dinosaurPrefab);
            dino.transform.SetParent(spawnPoints[i]);
            dino.transform.localPosition = Vector3.zero;
            dino.transform.localRotation = Quaternion.identity;
            dino.transform.localScale = Vector3.one;

            dino.Initialize(dataList[i], team);

            team.Dinosaurs.Add(dino);
        }
    }

    private IEnumerator BattleLoop()
    {
        while (!playerTeam.IsDefeated() && !enemyTeam.IsDefeated())
        {
            Dinosaur current = turnManager.GetNextTurn();

            if (current == null)
                yield break;

            Debug.Log($"Turn Started: {current.Name}");

            if (current.OwnerTeam == playerTeam)
            {
                yield return PlayerTurn(current);
            }
            else
            {
                yield return EnemyTurn(current);
            }

            yield return new WaitForSeconds(turnDelay);
        }

        EndBattle();
    }

    private IEnumerator PlayerTurn(Dinosaur attacker)
    {
        selectedAttacker = attacker;
        waitingForTarget = true;

        attacker.SetSelected(true);

        foreach (var enemy in enemyTeam.GetAlive())
        {
            enemy.SetClickable(OnPlayerTargetSelected);
        }

        Debug.Log($"Player Turn: {attacker.Name}");

        while (waitingForTarget)
        {
            yield return null;
        }

        DisableEnemySelection();

        attacker.SetSelected(false);
    }

    private void OnPlayerTargetSelected(Dinosaur target)
    {
        if (!waitingForTarget)
            return;

        attackSystem.Attack(selectedAttacker, target);

        waitingForTarget = false;
    }

    private IEnumerator EnemyTurn(Dinosaur attacker)
    {
        Debug.Log($"Enemy Turn: {attacker.Name}");

        yield return new WaitForSeconds(0.5f);

        Dinosaur target = targetSelector.SelectRandomTarget(playerTeam);

        if (target != null)
        {
            attackSystem.Attack(attacker, target);
        }
    }

    private void DisableEnemySelection()
    {
        foreach (var enemy in enemyTeam.Dinosaurs)
        {
            enemy.SetClickable(null);
        }
    }

    private void EndBattle()
    {
        isBattleActive = false;
        bool playerLost = playerTeam.IsDefeated();

        if (playerLost)
            Debug.Log("GAME OVER - Player Lost");
        else
            Debug.Log("VICTORY - Player Won");

        MainMenuPopup menu = UIManager.Instance.GetMainMenu();

        if (menu != null)
        {
            menu.gameObject.SetActive(true);
        }

        foreach (Dinosaur dino in playerTeam.Dinosaurs)
        {
            Destroy(dino.gameObject);
        }
        foreach (Dinosaur dino in enemyTeam.Dinosaurs)
        {
            Destroy(dino.gameObject);
        }

    }
}