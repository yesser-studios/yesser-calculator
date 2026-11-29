using YesserCalculator.Extension;

namespace YesserCalculator.Operations.Exponents;

public class Extension : IExtension
{
    public string Id
        => "16c6a04b-1294-4f78-a668-d8e56b245065";

    public string DisplayName
        => "Exponential Operations";

    public IEnumerable<IOperation> GetOperationList()
    {
        return [new Power(), new Root(), new Factorial(), new Logarithm(), new NaturalLogarithm(), new TimesE()];
    }
}
