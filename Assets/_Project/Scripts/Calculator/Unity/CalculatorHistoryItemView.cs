using TMPro;
using UnityEngine;

namespace Calculator.Unity
{
    public sealed class CalculatorHistoryItemView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _label;

        public void Bind(string expression, string result)
        {
            _label.text = $"{expression} = {result}";
        }
    }
}
