namespace Overlay.Core.Points;

public class PointsPolicy
{
    public int PointsForPosition(int position)
    {
        if (position <= 0) return 0;
        if (position > 40) position = 40;
        // NASCAR-style descending 40..1
        return 41 - position;
    }

    public int WinnerBonus => 3;
    public int PoleBonus => 1;
    public int LedAnyLapsBonus => 1;
    public int MostLapsLedBonus => 1;
    public int FastestLapBonus => 1;
}