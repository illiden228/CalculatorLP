using Calculator.Infrastructure;
using Calculator.Runtime;
using Calculator.Unity;
using Dialogs.Runtime;
using Dialogs.Unity;
using VContainer;
using VContainer.Unity;

namespace Calculator.App.Bootstrap
{
    public sealed class AppProjectLifetimeScope : LifetimeScope
    {
        [UnityEngine.SerializeField] private CalculatorView _calculatorView;
        [UnityEngine.SerializeField] private ErrorDialogView _errorDialogView;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<ExpressionEvaluator>(Lifetime.Singleton);
            builder.Register<EvaluateExpressionUseCase>(Lifetime.Singleton);
            builder.Register<LoadCalculatorStateUseCase>(Lifetime.Singleton);
            builder.Register<SaveCalculatorStateUseCase>(Lifetime.Singleton);
            builder.Register<ICalculatorStateRepository>(_ => new JsonCalculatorStateRepository(), Lifetime.Singleton);
            builder.RegisterInstance<ICalculatorView>(_calculatorView);
            builder.RegisterInstance(_errorDialogView);
            builder.Register<IErrorDialogService, ErrorDialogService>(Lifetime.Singleton);
            builder.RegisterEntryPoint<CalculatorPresenter>(Lifetime.Singleton);
        }
    }
}
