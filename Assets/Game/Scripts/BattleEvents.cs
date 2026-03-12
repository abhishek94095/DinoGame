using System;

public static class BattleEvents
{
    public static Action<Dinosaur> OnTurnStarted;
    public static Action<Dinosaur, Dinosaur, int> OnAttack;

    public static void RaiseTurnStarted(Dinosaur dinosaur)
    {
        OnTurnStarted?.Invoke(dinosaur);
    }

    public static void RaiseAttack(Dinosaur attacker, Dinosaur target, int damage)
    {
        OnAttack?.Invoke(attacker, target, damage);
    }
}