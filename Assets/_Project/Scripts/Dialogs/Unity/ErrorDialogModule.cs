using Dialogs.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dialogs.Unity
{
    public sealed class ErrorDialogView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private Button _closeButton;
        private GameObject TargetRoot => _root != null ? _root : gameObject;

        private void Awake()
        {
            _closeButton.onClick.AddListener(Hide);
        }

        private void OnDestroy()
        {
            _closeButton.onClick.RemoveListener(Hide);
        }

        public void Show(string message)
        {
            _messageText.text = message;
            TargetRoot.SetActive(true);
            TargetRoot.transform.SetAsLastSibling();
        }

        public void Hide()
        {
            TargetRoot.SetActive(false);
        }
    }

    public sealed class ErrorDialogService : IErrorDialogService
    {
        private const string INVALID_EXPRESSION_MESSAGE = "Please check the entered expression.";

        private readonly ErrorDialogView _errorDialogView;

        public ErrorDialogService(ErrorDialogView errorDialogView)
        {
            _errorDialogView = errorDialogView;
        }

        public void ShowInvalidExpressionMessage()
        {
            _errorDialogView.Show(INVALID_EXPRESSION_MESSAGE);
        }
    }
}
