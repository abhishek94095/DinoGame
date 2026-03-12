using System.Collections.Generic;
using System.Linq;

public class TurnManager
{
    private Queue<Dinosaur> turnQueue = new();

    public void Initialize(List<Dinosaur> dinos)
    {
        var ordered = dinos.OrderByDescending(d => d.Speed);

        foreach (var dino in ordered)
            turnQueue.Enqueue(dino);
    }

    public Dinosaur GetNextTurn()
    {
        while (turnQueue.Count > 0)
        {
            var dino = turnQueue.Dequeue();

            if (dino.IsAlive)
            {
                turnQueue.Enqueue(dino);
                return dino;
            }
        }

        return null;
    }
}