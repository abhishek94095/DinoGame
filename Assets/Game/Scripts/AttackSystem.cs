using UnityEngine;

public class AttackSystem
{
    public void Attack(Dinosaur attacker, Dinosaur target)
    {
        if (attacker == null || target == null) return;

        int damage = attacker.AttackPower;
        target.TakeDamage(damage);
        Debug.Log($"{attacker.Name} attacked {target.Name} for {damage} damage");

        if (!target.IsAlive) Debug.Log($"{target.Name} has been defeated!");
    }
}