using System.Text.RegularExpressions;

namespace Calculator.Runtime
{
    public sealed class ExpressionEvaluator
    {
        private const string VALID_EXPRESSION_PATTERN = @"^\d+\+\d+$";
        private static readonly Regex ValidExpressionRegex = new(VALID_EXPRESSION_PATTERN, RegexOptions.Compiled);

        public EvaluationResult Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression) || !ValidExpressionRegex.IsMatch(expression))
            {
                return EvaluationResult.Error(expression);
            }

            var parts = expression.Split('+');
            if (!int.TryParse(parts[0], out var left) || !int.TryParse(parts[1], out var right))
            {
                return EvaluationResult.Error(expression);
            }

            return EvaluationResult.Success(expression, (left + right).ToString());
        }
    }

    public readonly struct EvaluationResult
    {
        private EvaluationResult(string expression, string output, bool isError)
        {
            Expression = expression;
            Output = output;
            IsError = isError;
        }

        public string Expression { get; }

        public string Output { get; }

        public bool IsError { get; }

        public static EvaluationResult Success(string expression, string output)
        {
            return new EvaluationResult(expression, output, false);
        }

        public static EvaluationResult Error(string expression)
        {
            return new EvaluationResult(expression, "Error", true);
        }
    }
}
