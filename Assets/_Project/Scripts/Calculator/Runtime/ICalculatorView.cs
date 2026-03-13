using System;
using System.Collections.Generic;

namespace Calculator.Runtime
{
    public interface ICalculatorView
    {
        event Action<string> InputChanged;

        event Action ResultRequested;

        string Input { get; }

        void SetInputWithoutNotify(string value);

        void SetHistory(IReadOnlyList<CalculationEntry> history);
    }
}
