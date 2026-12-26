using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    public enum LegalPage { Privacy, Terms }

    /// <summary>Shows the Privacy Policy or the Terms of Use. The texts are made by Website/build.mjs, so the game and the website say the same.</summary>
    public class LegalScreen : AnimatedScreen
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text body;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private Button closeButton;

        public override bool IsPopup => true;

        private void Awake() { closeButton.onClick.AddListener(() => Stack?.Pop()); }

        public override void OnShow(object args)
        {
            var page = args is LegalPage p ? p : LegalPage.Privacy;
            title.SetText(page == LegalPage.Terms ? "TERMS OF USE" : "PRIVACY POLICY");
            var text = Resources.Load<TextAsset>(ResourcePath(page));
            body.text = text != null ? text.text : "";
            scroll.StopMovement();
            scroll.content.anchoredPosition = new Vector2(scroll.content.anchoredPosition.x, 0f);
        }

        public static string ResourcePath(LegalPage page) => page == LegalPage.Terms ? "Legal/terms" : "Legal/privacy";
    }
}
