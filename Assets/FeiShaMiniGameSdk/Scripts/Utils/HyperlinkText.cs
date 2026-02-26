namespace Core.FeiShaMiniGameSdk
{
    using UnityEngine;
    using TMPro;
    using UnityEngine.EventSystems;
    
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class HyperlinkText : MonoBehaviour, IPointerClickHandler
    {
        private TextMeshProUGUI _textMesh;

        private const string PRIVACY_URL = "https://app.feisha.cc/privacy_policy.php?cp=chentai";
        private const string USER_AGREEMENT_URL = "https://app.feisha.cc/user_agreement.html";

        private void Awake()
        {
            _textMesh = GetComponent<TextMeshProUGUI>();
            _textMesh.richText = true;
            _textMesh.raycastTarget = true;
        }
        
        public void OnPointerClick(PointerEventData eventData)
        {
            int linkIndex = TMP_TextUtilities.FindIntersectingLink(_textMesh, eventData.position, null);
            if (linkIndex != -1)
            {
                TMP_LinkInfo linkInfo = _textMesh.textInfo.linkInfo[linkIndex];
                string linkId = linkInfo.GetLinkID();
                switch (linkId)
                {
                    case "user_agreement":
                        LogUtility.Log("打开用户协议");
                        LinkUtility.OpenLink(USER_AGREEMENT_URL);
                        break;
                    case "privacy":
                        LogUtility.Log("打开隐私协议");
                        LinkUtility.OpenLink(PRIVACY_URL);
                        break;
                }
            }
        }
    }
}