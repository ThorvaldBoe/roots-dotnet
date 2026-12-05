namespace Roots.Tests;

public sealed class SharedNumericalContractsTests
{
    [Fact]
    public void SamplesIntervalsAndParabolasMatchPinnedUtilityFixtures()
    {
        var samples=new[]{new Roots.Sample<double>(0,0),new Roots.Sample<double>(1,1),new Roots.Sample<double>(1,-1),new Roots.Sample<double>(-1,0),new Roots.Sample<double>(-1,1)};
        var expected=new[,]{{true,true,true,true,true},{true,false,true,true,false},{true,true,false,true,true},{true,true,true,true,true},{true,false,true,true,false}};
        for(var i=0;i<samples.Length;i++) for(var j=0;j<samples.Length;j++) Assert.Equal(expected[i,j],samples[i].IsBracketedWith(samples[j]));
        Assert.True(new Roots.Interval<double>(new(0,0),new(0,0)).IsBracketed);
        Assert.True(new Roots.Interval<float>(new(0,0),new(1,0)).IsBracketed);
        Assert.True(new Roots.Interval<double>(new(0,0),new(0,1)).IsBracketed);
        Assert.True(new Roots.Interval<double>(new(-1,0),new(0,0)).IsBracketed);
        Assert.True(new Roots.Interval<double>(new(-1,0),new(0,1)).IsBracketed);
        Assert.True(new Roots.Interval<float>(new(-1,-1),new(0,1)).IsBracketed);
        Assert.True(new Roots.Interval<double>(new(0,1),new(1,-1)).IsBracketed);
        Assert.False(new Roots.Interval<double>(new(0,1),new(1,1)).IsBracketed);
        Assert.False(new Roots.Interval<double>(new(-1,-1),new(1,-1)).IsBracketed);
        var parabolaInputs=new[]{
            (new Roots.Sample<double>(-10,99),new Roots.Sample<double>(-2,3),new Roots.Sample<double>(0,-1)),
            (new Roots.Sample<double>(10,99),new Roots.Sample<double>(2,3),new Roots.Sample<double>(0,-1)),
            (new Roots.Sample<double>(-3,8),new Roots.Sample<double>(2,3),new Roots.Sample<double>(0,-1))
        };
        foreach(var input in parabolaInputs){var p=Roots.Parabola<double>.FromThreePoints(input.Item1,input.Item2,input.Item3);Assert.Equal(1d,p.A);Assert.Equal(0d,p.B);Assert.Equal(-1d,p.C);}
    }
}
