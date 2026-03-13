using NUnit.Framework;

namespace Calculator.Tests.EditMode
{
    public sealed class ExpressionEvaluatorTests
    {
        private Runtime.ExpressionEvaluator _evaluator;
        private Runtime.EvaluateExpressionUseCase _useCase;
        private Runtime.CalculatorState _state;

        [SetUp]
        public void SetUp()
        {
            _evaluator = new Runtime.ExpressionEvaluator();
            _useCase = new Runtime.EvaluateExpressionUseCase(_evaluator);
            _state = new Runtime.CalculatorState();
        }

        [TestCase("54+21", "75")]
        [TestCase("45+00", "45")]
        [TestCase("0+0", "0")]
        public void Evaluate_ReturnsSum_ForValidExpression(string expression, string expected)
        {
            var result = _evaluator.Evaluate(expression);

            Assert.That(result.IsError, Is.False);
            Assert.That(result.Output, Is.EqualTo(expected));
        }

        [TestCase("")]
        [TestCase("45+-88")]
        [TestCase("98.12+48.1")]
        [TestCase("abc")]
        [TestCase("123")]
        public void Evaluate_ReturnsError_ForInvalidExpression(string expression)
        {
            var result = _evaluator.Evaluate(expression);

            Assert.That(result.IsError, Is.True);
            Assert.That(result.Output, Is.EqualTo("Error"));
        }

        [Test]
        public void Execute_StoresInputAndHistory()
        {
            var result = _useCase.Execute(_state, "12+30");

            Assert.That(result.Output, Is.EqualTo("42"));
            Assert.That(_state.CurrentInput, Is.EqualTo("12+30"));
            Assert.That(_state.History, Has.Count.EqualTo(1));
            Assert.That(_state.History[0].Expression, Is.EqualTo("12+30"));
            Assert.That(_state.History[0].Result, Is.EqualTo("42"));
            Assert.That(_state.History[0].IsError, Is.False);
        }

        [Test]
        public void Execute_StoresErrorEntry_ForInvalidExpression()
        {
            var result = _useCase.Execute(_state, "45+-88");

            Assert.That(result.IsError, Is.True);
            Assert.That(_state.CurrentInput, Is.EqualTo("45+-88"));
            Assert.That(_state.History, Has.Count.EqualTo(1));
            Assert.That(_state.History[0].Result, Is.EqualTo("Error"));
            Assert.That(_state.History[0].IsError, Is.True);
        }
    }
}
