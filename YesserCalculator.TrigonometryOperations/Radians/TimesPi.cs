using YesserCalculator.Extension;

namespace YesserCalculator.Operations.Trigonometry;

public class TimesPi : IOperation
{
    public double Execute(double number1, double number2)
    {
        return number1 * double.Pi;
    }

    public string Symbol => "pi";
    public string DisplaySymbol => "n×π";
}
