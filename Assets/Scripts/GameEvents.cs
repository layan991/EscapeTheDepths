using System;

public static class GameEvents
{
    public static event Action FinalExitReached;

    public static void ReachFinalExit()
    {
        FinalExitReached?.Invoke();
    }
}