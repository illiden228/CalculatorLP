using System;
using System.Collections.Generic;
using Calculator.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Calculator.Unity
{
    public sealed class CalculatorView : MonoBehaviour, ICalculatorView
    {
        [SerializeField] private TMP_InputField _inputField;
        [SerializeField] private Button _resultButton;
        [SerializeField] private CalculatorHistoryItemView _historyItemPrefab;
        [SerializeField] private Transform _historyContainer;
        [SerializeField] private int _maxVisibleHistoryItems = 100;

        private readonly List<CalculatorHistoryItemView> _historyItemViews = new();

        public event Action<string> InputChanged;

        public event Action ResultRequested;

        public string Input => _inputField.text;

        private void Awake()
        {
            _inputField.onValueChanged.AddListener(OnInputValueChanged);
            _resultButton.onClick.AddListener(OnResultButtonClicked);
        }

        private void OnDestroy()
        {
            _inputField.onValueChanged.RemoveListener(OnInputValueChanged);
            _resultButton.onClick.RemoveListener(OnResultButtonClicked);
        }

        public void SetInputWithoutNotify(string value)
        {
            _inputField.SetTextWithoutNotify(value);
        }

        public void SetHistory(IReadOnlyList<CalculationEntry> history)
        {
            var visibleCount = Mathf.Min(history.Count, _maxVisibleHistoryItems);
            EnsureHistoryItemCount(visibleCount);

            for (var i = 0; i < _historyItemViews.Count; i++)
            {
                var isVisible = i < visibleCount;
                _historyItemViews[i].gameObject.SetActive(isVisible);

                if (!isVisible)
                {
                    continue;
                }

                var entry = history[history.Count - 1 - i];
                _historyItemViews[i].Bind(entry.Expression, entry.Result);
            }
        }

        private void OnInputValueChanged(string value)
        {
            InputChanged?.Invoke(value);
        }

        private void OnResultButtonClicked()
        {
            ResultRequested?.Invoke();
        }

        private void EnsureHistoryItemCount(int count)
        {
            while (_historyItemViews.Count < count)
            {
                var itemView = Instantiate(_historyItemPrefab, _historyContainer);
                _historyItemViews.Add(itemView);
            }
        }
    }
}
