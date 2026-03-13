using System.Collections.Generic;
using UnityEngine;

public class TargetSelector
{
    public Dinosaur SelectRandomTarget(Team enemyTeam)
    {
        List<Dinosaur> aliveEnemies = enemyTeam.GetAlive();

        if (aliveEnemies.Count == 0)
            return null;

        int index = Random.Range(0, aliveEnemies.Count);

        return aliveEnemies[index];
    }
}