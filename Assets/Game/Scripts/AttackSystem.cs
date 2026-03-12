public class AttackSystem
{
    public void Attack(Dinosaur attacker, Dinosaur target)
    {
        int damage = attacker.AttackPower;
        target.TakeDamage(damage);
        BattleEvents.RaiseAttack(attacker, target, damage);
    }
}