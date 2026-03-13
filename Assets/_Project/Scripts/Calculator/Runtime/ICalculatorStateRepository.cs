namespace Calculator.Runtime
{
    public interface ICalculatorStateRepository
    {
        CalculatorState Load();

        void Save(CalculatorState state);
    }
}
