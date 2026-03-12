using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private DinosaurDatabase dinosaurDatabase;
    [SerializeField] private Dinosaur dinosaurPrefab;
    [SerializeField] private Transform playerSpawnRoot;
    [SerializeField] private Transform enemySpawnRoot;
    [SerializeField] private int teamSize = 2;
    [SerializeField] private float turnDelay = 1f;

    private Team playerTeam;
    private Team enemyTeam;
    private TurnManager turnManager;
    private AttackSystem attackSystem;
    private TargetSelector targetSelector;

    private void Start()
    {
        playerTeam = new Team();
        enemyTeam = new Team();

        turnManager = new TurnManager();
        attackSystem = new AttackSystem();
        targetSelector = new TargetSelector();

        StartCoinFlip();
    }

    private void StartCoinFlip()
    {
        CoinFlipPopup coinFlipPopup = UIManager.Instance.GetPopup<CoinFlipPopup>();
        coinFlipPopup.Setup(OnCoinFlipResult);
        coinFlipPopup.ShowWithAnimation();
    }

    private void OnCoinFlipResult(bool playerWon)
    {
        ChooseDinosaurPopup popup = UIManager.Instance.GetPopup<ChooseDinosaurPopup>();
        popup.Setup(dinosaurDatabase.dinosaurs, OnPlayerSelectionComplete);
        popup.ShowWithAnimation();
    }

    private void OnPlayerSelectionComplete(List<DinosaurData> selectedDinosaurs)
    {
        CreatePlayerTeam(selectedDinosaurs);
        CreateEnemyTeam();
        StartBattle();
    }

    private void CreatePlayerTeam(List<DinosaurData> selectedDinosaurs)
    {
        playerTeam.Dinosaurs.Clear();

        for (int index = 0; index < selectedDinosaurs.Count; index++)
        {
            Dinosaur spawnedDinosaur = Instantiate(dinosaurPrefab, playerSpawnRoot);
            spawnedDinosaur.Initialize(selectedDinosaurs[index], playerTeam);
            playerTeam.Dinosaurs.Add(spawnedDinosaur);
        }
    }

    private void CreateEnemyTeam()
    {
        enemyTeam.Dinosaurs.Clear();
        List<DinosaurData> pool = new List<DinosaurData>(dinosaurDatabase.dinosaurs);

        for (int index = 0; index < teamSize; index++)
        {
            int randomIndex = Random.Range(0, pool.Count);
            DinosaurData data = pool[randomIndex];
            pool.RemoveAt(randomIndex);
            Dinosaur spawnedDinosaur = Instantiate(dinosaurPrefab, enemySpawnRoot);

            spawnedDinosaur.Initialize(data, enemyTeam);
            enemyTeam.Dinosaurs.Add(spawnedDinosaur);
        }
    }

    private void StartBattle()
    {
        List<Dinosaur> allDinosaurs = new List<Dinosaur>();

        allDinosaurs.AddRange(playerTeam.Dinosaurs);
        allDinosaurs.AddRange(enemyTeam.Dinosaurs);
        turnManager.Initialize(allDinosaurs);

        StartCoroutine(BattleLoop());
    }

    private IEnumerator BattleLoop()
    {
        while (!playerTeam.IsDefeated() && !enemyTeam.IsDefeated())
        {
            Dinosaur attacker = turnManager.GetNextTurn();
            BattleEvents.RaiseTurnStarted(attacker);

            if (attacker.OwnerTeam == playerTeam)
            {
                yield return StartCoroutine(PlayerTurn(attacker));
            }
            else
            {
                yield return StartCoroutine(EnemyTurn(attacker));
            }
        }

        string winner = playerTeam.IsDefeated() ? "Enemy" : "Player";
        GameEndPopup popup = UIManager.Instance.GetPopup<GameEndPopup>();
        popup.ShowResult(winner);
        popup.ShowWithAnimation();
    }

    private IEnumerator PlayerTurn(Dinosaur attacker)
    {
        Dinosaur selectedTarget = null;
        TargetSelectionPopup popup = UIManager.Instance.GetPopup<TargetSelectionPopup>();
        popup.Setup(enemyTeam.GetAlive(), (target) => selectedTarget = target);
        popup.ShowWithAnimation();

        while (selectedTarget == null)
        {
            yield return null;
        }

        attackSystem.Attack(attacker, selectedTarget);
        yield return new WaitForSeconds(turnDelay);
    }

    private IEnumerator EnemyTurn(Dinosaur attacker)
    {
        Dinosaur target = targetSelector.SelectTarget(attacker, playerTeam);
        attackSystem.Attack(attacker, target);
        yield return new WaitForSeconds(turnDelay);
    }
}