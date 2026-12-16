using YesserCalculator.Extension;

namespace YesserCalculator.Models.Operations;


public class OperationGroup
{
    public IEnumerable<IOperation> Operations { get; private set; }
    public int Length { get => Operations.Count(); }

    private OperationGroup(IEnumerable<IOperation> operations)
    {
        this.Operations = operations;
    }

    public static OperationGroup? Create(params IEnumerable<IOperation> operations)
    {
        if (operations.Count() > 5)
            return null;
        return new OperationGroup(operations);
    }
}
