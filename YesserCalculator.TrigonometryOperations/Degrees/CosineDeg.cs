using YesserCalculator.Extension;

namespace YesserCalculator.Operations.Trigonometry;

public class CosineDeg : IOperation
{
    public double Execute(double number1, double number2)
    {
        return Math.Round(Math.Cos(double.Pi * number2 / 180), 15);
    }

    public string Symbol => "cos_deg";
    public string DisplaySymbol => "cos°";
}
