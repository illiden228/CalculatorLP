using System;
using System.Collections.Generic;

namespace Calculator.Runtime
{
    [Serializable]
    public sealed class CalculatorState
    {
        public string CurrentInput = string.Empty;
        public List<CalculationEntry> History = new();
    }

    [Serializable]
    public sealed class CalculationEntry
    {
        public string Expression;

        public string Result;

        public bool IsError;

        public CalculationEntry()
        {
        }

        public CalculationEntry(string expression, string result, bool isError)
        {
            Expression = expression;
            Result = result;
            IsError = isError;
        }
    }
}
