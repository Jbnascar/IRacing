using Overlay.Core.Points;
using Xunit;

namespace Overlay.Core.Tests;

public class PointsCalculatorTests
{
    [Fact]
    public void FinishPoints_MapCorrectly()
    {
        var calc = new PointsCalculator();
        Assert.Equal(40, calc.FinishPointsForPosition(1));
        Assert.Equal(39, calc.FinishPointsForPosition(2));
        Assert.Equal(1, calc.FinishPointsForPosition(40));
    }

    [Fact]
    public void Bonuses_AreApplied()
    {
        var calc = new PointsCalculator();
        // P5 => 36 points base, plus win(3), pole(1), led(1), most(1), fastest(1) = +7 => 43
        int total = calc.TotalForResult(5, isWinner:true, startedOnPole:true, ledAnyLaps:true, mostLapsLed:true, fastestLap:true);
        Assert.Equal(36 + 3 + 1 + 1 + 1 + 1, total);
    }

    [Fact]
    public void TotalWithBaseAndPenalty_Computes()
    {
        var calc = new PointsCalculator();
        int race = calc.TotalForResult(10, isWinner:false, startedOnPole:false, ledAnyLaps:true, mostLapsLed:false, fastestLap:false);
        int basePts = 2000;
        int penalty = 5;
        int total = basePts + race - penalty;
        // P10 => 31 base, +1 led = 32; 2000 + 32 - 5 = 2027
        Assert.Equal(2027, total);
    }
}