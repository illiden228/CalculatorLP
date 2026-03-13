using System.IO;
using NUnit.Framework;

namespace Calculator.Tests.EditMode
{
    public sealed class CalculatorStateRepositoryTests
    {
        private string _filePath;

        [SetUp]
        public void SetUp()
        {
            _filePath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), "calculator-state.json");
        }

        [TearDown]
        public void TearDown()
        {
            var directoryPath = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directoryPath) && Directory.Exists(directoryPath))
            {
                Directory.Delete(directoryPath, true);
            }
        }

        [Test]
        public void Load_ReturnsEmptyState_WhenFileDoesNotExist()
        {
            var repository = new Infrastructure.JsonCalculatorStateRepository(_filePath);

            var state = repository.Load();

            Assert.That(state.CurrentInput, Is.EqualTo(string.Empty));
            Assert.That(state.History, Is.Empty);
        }

        [Test]
        public void SaveAndLoad_RoundTripsState()
        {
            var repository = new Infrastructure.JsonCalculatorStateRepository(_filePath);
            var sourceState = new Runtime.CalculatorState
            {
                CurrentInput = "34+47"
            };
            sourceState.History.Add(new Runtime.CalculationEntry("12+30", "42", false));
            sourceState.History.Add(new Runtime.CalculationEntry("45+-88", "Error", true));

            repository.Save(sourceState);
            var restoredState = repository.Load();

            Assert.That(restoredState.CurrentInput, Is.EqualTo("34+47"));
            Assert.That(restoredState.History, Has.Count.EqualTo(2));
            Assert.That(restoredState.History[0].Expression, Is.EqualTo("12+30"));
            Assert.That(restoredState.History[0].Result, Is.EqualTo("42"));
            Assert.That(restoredState.History[1].IsError, Is.True);
        }
    }
}
