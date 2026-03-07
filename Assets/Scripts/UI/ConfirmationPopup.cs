using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ConfirmationPopup : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private TextMeshProUGUI title;
    
    [SerializeField]
    private TextMeshProUGUI message;
    
    [SerializeField]
    private Button confirmButton;
    
    [SerializeField]
    private Button declineButton;
    
    [SerializeField]
    private GameObject confirmationPopupObject;

    public string ObservableMessage
    {
        get => message.text;
        set => message.text = value;
    }

    public void Show(string titleText, string messageText, UnityAction confirmAction, UnityAction declineAction = null, float delay = 0f)
    {
        title.text = titleText;
        message.text = messageText;
        confirmButton.onClick.AddListener(confirmAction);
        if (declineAction != null)
        {
            declineButton.onClick.AddListener(declineAction);
        }
        confirmButton.onClick.AddListener(Hide);
        declineButton.onClick.AddListener(Hide);

        if (delay <= 0)
        {
            confirmationPopupObject.SetActive(true);
        }
        else
        {
            StartCoroutine(Show(delay));
        }
    }

    private IEnumerator Show(float delay)
    {
        yield return new WaitForSeconds(delay);
        confirmationPopupObject.SetActive(true);
    }

    public void Hide()
    {
        confirmationPopupObject.SetActive(false);

        title.text = string.Empty;
        message.text = string.Empty;
        confirmButton.onClick.RemoveAllListeners();
        declineButton.onClick.RemoveAllListeners();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        var linkIndex = TMP_TextUtilities.FindIntersectingLink(message, eventData.position, eventData.pressEventCamera);

        if (linkIndex != -1)
        {
            var linkInfo = message.textInfo.linkInfo[linkIndex];
            var linkId = linkInfo.GetLinkID();

            if (linkId == UrlUtils.TMPLinkId)
            {
                UrlUtils.GoToTranslateUrl(linkInfo.GetLinkText().ToLower());
            }
        }
    }
}
