namespace Overlay.Core.Points;

public class PointsCalculator
{
    private readonly PointsPolicy _policy;

    public PointsCalculator() : this(new PointsPolicy()) {}
    public PointsCalculator(PointsPolicy policy) => _policy = policy;

    public int FinishPointsForPosition(int position) => _policy.PointsForPosition(position);

    public int TotalForResult(
        int finishPosition,
        bool isWinner,
        bool startedOnPole,
        bool ledAnyLaps,
        bool mostLapsLed,
        bool fastestLap)
    {
        int total = _policy.PointsForPosition(finishPosition);
        if (isWinner) total += _policy.WinnerBonus;
        if (startedOnPole) total += _policy.PoleBonus;
        if (ledAnyLaps) total += _policy.LedAnyLapsBonus;
        if (mostLapsLed) total += _policy.MostLapsLedBonus;
        if (fastestLap) total += _policy.FastestLapBonus;
        return total;
    }
}