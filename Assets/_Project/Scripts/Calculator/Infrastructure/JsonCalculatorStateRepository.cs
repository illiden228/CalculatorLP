using System.IO;
using Calculator.Runtime;
using Unity.Plastic.Newtonsoft.Json;
using Unity.Plastic.Newtonsoft.Json.Serialization;
using UnityEngine;

namespace Calculator.Infrastructure
{
    public sealed class JsonCalculatorStateRepository : ICalculatorStateRepository
    {
        private const string FILE_NAME = "calculator-state.json";
        private static readonly JsonSerializerSettings SerializerSettings = new()
        {
            Formatting = Formatting.Indented,
            ContractResolver = new DefaultContractResolver()
        };

        private readonly string _filePath;

        public JsonCalculatorStateRepository()
        {
            _filePath = Path.Combine(Application.persistentDataPath, FILE_NAME);
        }

        public JsonCalculatorStateRepository(string filePath)
        {
            _filePath = filePath;
        }

        public CalculatorState Load()
        {
            if (!File.Exists(_filePath))
            {
                return new CalculatorState();
            }

            var json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new CalculatorState();
            }

            var state = JsonConvert.DeserializeObject<CalculatorState>(json, SerializerSettings);
            return state ?? new CalculatorState();
        }

        public void Save(CalculatorState state)
        {
            var directoryPath = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            var json = JsonConvert.SerializeObject(state, SerializerSettings);
            File.WriteAllText(_filePath, json);
        }
    }
}
