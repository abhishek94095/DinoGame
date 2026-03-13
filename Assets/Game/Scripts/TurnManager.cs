using System.Collections.Generic;
using System.Linq;

public class TurnManager
{
    private Queue<Dinosaur> turnQueue = new Queue<Dinosaur>();

    public void Initialize(List<Dinosaur> allDinosaurs)
    {
        turnQueue.Clear();
        var ordered = allDinosaurs.OrderByDescending(d => d.Speed);

        foreach (var dino in ordered)
        {
            turnQueue.Enqueue(dino);
        }
    }

    public Dinosaur GetNextTurn()
    {
        while (turnQueue.Count > 0)
        {
            Dinosaur dino = turnQueue.Dequeue();

            if (dino.IsAlive)
            {
                turnQueue.Enqueue(dino);
                return dino;
            }
        }

        return null;
    }
}