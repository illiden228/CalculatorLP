namespace Calculator.Runtime
{
    public sealed class EvaluateExpressionUseCase
    {
        private readonly ExpressionEvaluator _expressionEvaluator;

        public EvaluateExpressionUseCase(ExpressionEvaluator expressionEvaluator)
        {
            _expressionEvaluator = expressionEvaluator;
        }

        public EvaluationResult Execute(CalculatorState state, string expression)
        {
            var result = _expressionEvaluator.Evaluate(expression);
            state.CurrentInput = expression;
            state.History.Add(new CalculationEntry(result.Expression, result.Output, result.IsError));
            return result;
        }
    }
}
