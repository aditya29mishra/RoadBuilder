using TMPro;
using UnityEngine;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>The progression hub screen prefab (tabs and rows), built from the same blocks as the other screens. Part of UIPrefabBuilder.BuildAll.</summary>
    public static partial class UIPrefabBuilder
    {
        private static GameObject BuildProgressHub()
        {
            var root = ScreenRoot<ProgressHubScreen>("ProgressHubScreen", ShowStyle.Fade, out var c);
            SkyVeil(c, 0.45f);
            c = DesignFrameRect(c);
            var header = Group(c, "Header"); var tabsGroup = Group(c, "Tabs");
            var back = SkyHeader(header, "PROGRESS", out var title);
            SkyCounter(header, "CoinCounter", "CoinsText", SpriteSlot.SkyIconCoin, 44, 280, new Vector2(-60, -170), out var coinsText);
            SkyCounter(header, "GemsPill", "GemsText", SpriteSlot.SkyIconGem, 366, 210, new Vector2(-540, -170), out var gems);
            SkyCounter(header, "ScrapCounter", "ScrapText", SpriteSlot.SkyIconScrap, 618, 210, new Vector2(-60, -310), out var scrap);

            var s = root.GetComponent<ProgressHubScreen>();
            for (int i = 0; i < 8; i++)
            {
                var tb = SkyBtn(tabsGroup, "Tab" + i, SpriteSlot.SkyButtonCalm, "TAB", 34, ColorToken.TextPrimary, TC, TC, new Vector2((i - 3.5f) * 232f, -168), new Vector2(222, 96));
                Port(tb.rt, TC, TC, new Vector2((i % 4 - 1.5f) * 460f, -390f - (i / 4) * 200f), 1.95f);      // portrait: two rows of four big tabs
                string row = "tabs.Array.data[" + i + "]";
                Ref(s, row + ".button", tb.button); Ref(s, row + ".image", tb.image); Ref(s, row + ".label", tb.label);
            }

            var board = SkyShape(c, "Board", SpriteSlot.SkyPanel, TC, TC, new Vector2(0, -278), new Vector2(1840, 706));
            var subtitle = SkyLabel(board.transform, "Subtitle", "", TextStyle.Heading, ColorToken.TextPrimary, 34, 20, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -24), new Vector2(1700, 44));
            const int Rows = 7;
            for (int i = 0; i < Rows; i++)
            {
                var rr = SkyShape(board.transform, "Row" + i, SpriteSlot.SkyRow, TC, TC, new Vector2(0, -(72 + i * 90)), new Vector2(1784, 84)).rectTransform;
                var t = SkyLabel(rr, "Title", "", TextStyle.Button, ColorToken.TextPrimary, 38, 20, TextAlignmentOptions.MidlineLeft, L, L, new Vector2(36, 0), new Vector2(600, 60));
                var d = SkyLabel(rr, "Detail", "", TextStyle.Button, ColorToken.TextSecondary, 30, 18, TextAlignmentOptions.MidlineLeft, L, L, new Vector2(660, 0), new Vector2(820, 76));
                d.textWrappingMode = TextWrappingModes.Normal;
                var btn = SkyBtn(rr, "ActionButton", SpriteSlot.SkyButtonCoral, "GO", 32, ColorToken.TextOnAccent, R, R, new Vector2(-10, 0), new Vector2(270, 74));
                btn.image.raycastPadding = new Vector4(0, -8, 0, -8);       // rows are 90 apart: the tap area fills that height
                // Portrait: the board fills the screen height and the seven rows share it equally.
                float band = 0.91f / Rows, top = 0.945f - i * band;
                PortS(rr, new Vector2(0.5f, top - band + 0.006f), new Vector2(0.5f, top - 0.006f), C, Vector2.zero, new Vector2(1784f, 0f));
                Port(t.rectTransform, L, L, new Vector2(40, 52), 1.6f, new Vector2(760, 60));
                Port(d.rectTransform, L, L, new Vector2(40, -58), 1.6f, new Vector2(760, 76));
                Port(btn.rt, R, R, new Vector2(-10, 0), 1.8f);
                string row = "rows.Array.data[" + i + "]";
                Ref(s, row + ".root", rr.gameObject); Ref(s, row + ".title", t); Ref(s, row + ".detail", d);
                Ref(s, row + ".button", btn.button); Ref(s, row + ".buttonLabel", btn.label); Ref(s, row + ".buttonImage", btn.image);
            }

            var footPill = SkyShape(c, "FooterPill", SpriteSlot.SkyPill, BC, BC, new Vector2(0, 18), new Vector2(1160, 62));
            var footer = SkyText(footPill.transform, "Footer", "", TextStyle.Button, 28, 16, new Vector4(36, 18, 36, 13));
            var prev = SkyBtn(c, "PrevButton", SpriteSlot.SkyButtonCream, "PREV", 36, ColorToken.TextPrimary, BC, BC, new Vector2(-760, 4), new Vector2(260, 88));
            var next = SkyBtn(c, "NextButton", SpriteSlot.SkyButtonCream, "NEXT", 36, ColorToken.TextPrimary, BC, BC, new Vector2(760, 4), new Vector2(260, 88));
            foreach (var b in new[] { prev, next }) b.image.raycastPadding = new Vector4(0, -4, 0, -4);

            PortS(board.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), TC, new Vector2(0, -800f), new Vector2(1872f, -(800f + 400f)));
            Port(subtitle.rectTransform, TC, TC, new Vector2(0, -24), 1.6f, new Vector2(1100, 44));
            Port(footPill.rectTransform, BC, BC, new Vector2(0, 270), 1.5f);
            Port(prev.rt, BC, BC, new Vector2(-420, 70), 1.9f);
            Port(next.rt, BC, BC, new Vector2(420, 70), 1.9f);
            PortraitDone(c);

            Ref(s, "coinsText", coinsText); Ref(s, "gemsText", gems); Ref(s, "scrapText", scrap); Ref(s, "titleText", title);
            Ref(s, "subtitleText", subtitle); Ref(s, "footerText", footer);
            Ref(s, "backButton", back.button); Ref(s, "prevButton", prev.button); Ref(s, "nextButton", next.button);
            return root;
        }
    }
}
