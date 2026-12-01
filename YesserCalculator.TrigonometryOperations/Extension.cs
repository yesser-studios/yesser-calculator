using YesserCalculator.Extension;

namespace YesserCalculator.Operations.Trigonometry;

public class Extension : IExtension
{
    public string Id
        => "ced7dbb1-abca-42e0-8698-518dd58dc06d";

    public string DisplayName
        => "Default Operations Extension";

    public IEnumerable<IOperation> GetOperationList()
    {
        return [
            new SineDeg(), new CosineDeg(), new TangentDeg(), new CotangentDeg(), new TimesPi(),
            new SineRad(), new CosineRad(), new TangentRad(), new CotangentRad()
        ];
    }
}
