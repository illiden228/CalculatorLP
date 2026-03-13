using System;
using Dialogs.Runtime;
using VContainer.Unity;

namespace Calculator.Runtime
{
    public sealed class CalculatorPresenter : IStartable, IDisposable
    {
        private readonly ICalculatorView _view;
        private readonly IErrorDialogService _errorDialogService;
        private readonly LoadCalculatorStateUseCase _loadCalculatorStateUseCase;
        private readonly SaveCalculatorStateUseCase _saveCalculatorStateUseCase;
        private readonly EvaluateExpressionUseCase _evaluateExpressionUseCase;

        private CalculatorState _state;

        public CalculatorPresenter(
            ICalculatorView view,
            IErrorDialogService errorDialogService,
            LoadCalculatorStateUseCase loadCalculatorStateUseCase,
            SaveCalculatorStateUseCase saveCalculatorStateUseCase,
            EvaluateExpressionUseCase evaluateExpressionUseCase)
        {
            _view = view;
            _errorDialogService = errorDialogService;
            _loadCalculatorStateUseCase = loadCalculatorStateUseCase;
            _saveCalculatorStateUseCase = saveCalculatorStateUseCase;
            _evaluateExpressionUseCase = evaluateExpressionUseCase;
        }

        public void Start()
        {
            _state = _loadCalculatorStateUseCase.Execute();
            _view.InputChanged += OnInputChanged;
            _view.ResultRequested += OnResultRequested;
            Render();
        }

        public void Dispose()
        {
            _view.InputChanged -= OnInputChanged;
            _view.ResultRequested -= OnResultRequested;
        }

        private void OnInputChanged(string input)
        {
            _state.CurrentInput = input;
            _saveCalculatorStateUseCase.Execute(_state);
        }

        private void OnResultRequested()
        {
            var result = _evaluateExpressionUseCase.Execute(_state, _view.Input);
            _saveCalculatorStateUseCase.Execute(_state);
            Render();

            if (result.IsError)
            {
                _errorDialogService.ShowInvalidExpressionMessage();
            }
        }

        private void Render()
        {
            _view.SetInputWithoutNotify(_state.CurrentInput);
            _view.SetHistory(_state.History);
        }
    }
}
