using System.Collections.Generic;

public class TargetSelector
{
    public Dinosaur SelectTarget(Dinosaur attacker, Team enemyTeam)
    {
        List<Dinosaur> aliveEnemies = enemyTeam.GetAlive();

        Dinosaur best = null;
        float bestScore = float.MaxValue;

        foreach (Dinosaur enemy in aliveEnemies)
        {
            float score = (float)enemy.GetHealth() / attacker.AttackPower;

            if (best == null || score < bestScore)
            {
                best = enemy;
                bestScore = score;
            }
        }

        return best;
    }
}