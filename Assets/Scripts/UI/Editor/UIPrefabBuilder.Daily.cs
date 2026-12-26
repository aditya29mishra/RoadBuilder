using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>Calendar, gem shop and the reward popup (concepts: Docs/incoming-art/ui-gpt/r2_calendar.png and r2_reward.png).</summary>
    public static partial class UIPrefabBuilder
    {
        private static GameObject BuildCalendar()
        {
            var root = ScreenRoot<CalendarScreen>("CalendarScreen", ShowStyle.Fade, out var full);
            SkyVeil(full, 0.3f);
            var c = DesignFrameRect(full);
            var s = root.GetComponent<CalendarScreen>();
            var back = SkyRoundIcon(c, "BackButton", SpriteSlot.SkyIconBack, TL, new Vector2(106, -106), 124, 78);

            // Left: ten days, five by two, big enough to see every gift, with the flame of the day streak on the upper edge.
            const float cell = 164f, tall = 318f, gap = 12f;
            var board = SkyShape(c, "Month", SpriteSlot.SkyPanel, C, C, new Vector2(-270, -34), new Vector2(5 * (cell + gap) + 44, 2 * (tall + gap) + 106)).rectTransform;
            var streak = SkyShape(board, "Streak", SpriteSlot.SkyPillYellow, TC, C, new Vector2(10, -14), new Vector2(210, 82)).rectTransform;
            SkyIcon(streak, SpriteSlot.SkyIconFlame, L, new Vector2(56, 10), 112, "Flame");
            var streakText = SkyLabel(streak, "Days", "0", TextStyle.Number, ColorToken.SkyInk, 56, 28, TextAlignmentOptions.Center, L, L, new Vector2(110, 0), new Vector2(110, 64));
            for (int i = 0; i < 10; i++)
            {
                var at = new Vector2(SkyPad + 28 + cell * 0.5f + (i % 5) * (cell + gap), -(SkyPad + 74 + tall * 0.5f + (i / 5) * (tall + gap)));
                var plate = SkyShape(board, "Day" + (i + 1), SpriteSlot.SkyRow, TL, C, at, new Vector2(cell, tall), true);
                var b = SkyClickable(plate);
                var frame = SkyShape(plate.transform, "Today", SpriteSlot.SkyCardFrame, C, C, Vector2.zero, new Vector2(cell + 8, tall + 8));
                var icon = SkyIcon(plate.transform, SpriteSlot.SkyIconGiftClosed, C, new Vector2(0, -16), 156);
                var day = SkyLabel(plate.transform, "Number", (i + 1).ToString(), TextStyle.Number, ColorToken.TextPrimary, 60, 30, TextAlignmentOptions.Center, TC, TC, new Vector2(0, -14), new Vector2(110, 70));
                var tick = SkyIcon(plate.transform, SpriteSlot.SkyIconTick, C, new Vector2(46, -92), 84, "Tick");
                string f = "days.Array.data[" + i + "]";
                Ref(s, f + ".button", b.button); Ref(s, f + ".plate", plate); Ref(s, f + ".icon", icon); Ref(s, f + ".frame", frame.gameObject); Ref(s, f + ".tick", tick.gameObject); Ref(s, f + ".day", day);
            }

            // Right: today. The challenge as a picture of car and world, then three missions as picture, bar and reward.
            var card = SkyShape(c, "Challenge", SpriteSlot.SkyPanel, C, C, new Vector2(560, 272), new Vector2(620, 300)).rectTransform;
            var pic = Rect("Picture", card); Place(pic, C, C, new Vector2(0, 0), new Vector2(580, 260)); pic.gameObject.AddComponent<RectMask2D>();
            var worldPic = SkyIcon(pic, SpriteSlot.None, C, Vector2.zero, 580, "World");
            var window = Img(pic, "Window", SpriteSlot.SkyCardWindow, ColorToken.Tint); Stretch(window.rectTransform, -2, -2, -2, -2);
            var carPic = SkyIcon(pic, SpriteSlot.None, C, new Vector2(-120, -40), 290, "Car");
            var reward = SkyShape(card, "Reward", SpriteSlot.SkyPillYellow, TL, C, new Vector2(140, -30), new Vector2(196, 66)).rectTransform;
            SkyIcon(reward, SpriteSlot.SkyIconCoin, L, new Vector2(46, 2), 68, "Coin");
            var coins = SkyLabel(reward, "Coins", "+0", TextStyle.Number, ColorToken.SkyInk, 40, 20, TextAlignmentOptions.Center, L, L, new Vector2(86, 0), new Vector2(116, 50));
            var done = SkyIcon(card, SpriteSlot.SkyIconTick, TL, new Vector2(60, -40), 92, "Done"); done.gameObject.SetActive(false);
            var go = SkyRoundIcon(card, "ChallengeButton", SpriteSlot.SkyIconPlay, R, new Vector2(-120, -10), 164, 92);
            go.rt.Find("Round").GetComponent<ThemedImage>().slot = SpriteSlot.SkyRoundCoral; go.rt.Find("Round").GetComponent<ThemedImage>().Apply();

            var list = SkyShape(c, "Missions", SpriteSlot.SkyPanel, C, C, new Vector2(560, -106), new Vector2(620, 400)).rectTransform;
            for (int i = 0; i < 3; i++)
            {
                var row = SkyShape(list, "Mission" + i, SpriteSlot.SkyRow, C, C, new Vector2(0, 124 - i * 124), new Vector2(580, 114)).transform;
                var icon = SkyIcon(row, SpriteSlot.SkyIconFlag, L, new Vector2(62, 0), 86);
                var track = SkyShape(row, "Track", SpriteSlot.SkyTrack, L, L, new Vector2(118, -14), new Vector2(240, 34)).rectTransform;
                var room = Rect("FillRoom", track); Stretch(room, 5, 5, 5, 5);
                var fill = Img(room, "Fill", SpriteSlot.SkyBarYellow, ColorToken.Tint).rectTransform; Stretch(fill);
                var count = SkyLabel(row, "Count", "0 / 1", TextStyle.Number, ColorToken.TextSecondary, 28, 16, TextAlignmentOptions.Center, L, L, new Vector2(118, 26), new Vector2(240, 36));
                var claim = SkyBtn(row, "ClaimButton", SpriteSlot.SkyButtonCalm, null, 30, ColorToken.TextPrimary, R, R, new Vector2(-10, 0), new Vector2(190, 92));
                var group = Rect("Reward", claim.rt); Stretch(group);
                SkyIcon(group, SpriteSlot.SkyIconCoin, C, new Vector2(-46, 3), 56, "Coin");
                var amount = SkyLabel(group, "Coins", "+0", TextStyle.Number, ColorToken.TextPrimary, 34, 18, TextAlignmentOptions.MidlineLeft, C, L, new Vector2(-14, 3), new Vector2(90, 44));
                var tick = SkyIcon(claim.rt, SpriteSlot.SkyIconTick, C, new Vector2(0, 2), 64, "Tick"); tick.gameObject.SetActive(false);
                string f = "missions.Array.data[" + i + "]";
                Ref(s, f + ".root", row.gameObject); Ref(s, f + ".icon", icon); Ref(s, f + ".fill", fill); Ref(s, f + ".count", count); Ref(s, f + ".claim", claim.button);
                Ref(s, f + ".claimImage", claim.image); Ref(s, f + ".reward", amount); Ref(s, f + ".rewardGroup", group.gameObject); Ref(s, f + ".tick", tick.gameObject);
            }

            // The week: five stars, then the gift.
            var week = SkyShape(c, "Week", SpriteSlot.SkyPill, C, C, new Vector2(560, -376), new Vector2(620, 92)).rectTransform;
            var stamps = new Object[5];
            for (int i = 0; i < 5; i++) stamps[i] = SkyIcon(week, SpriteSlot.SkyIconStarOff, L, new Vector2(76 + i * 90, 3), 76, "Stamp" + i);
            SkyIcon(week, SpriteSlot.SkyIconGift, R, new Vector2(-78, 6), 100, "Gift");

            Port(back.rt, TL, C, new Vector2(170, -170), 1.6f);
            Port(board, new Vector2(0.5f, 0.70f), C, Vector2.zero, 1.75f);
            Port(card, new Vector2(0.5f, 0.375f), C, Vector2.zero, 1.7f);
            Port(list, new Vector2(0.5f, 0.19f), C, Vector2.zero, 1.7f);
            Port(week, new Vector2(0.5f, 0.05f), C, Vector2.zero, 1.7f);
            PortraitDone(c);

            Ref(s, "backButton", back.button); Ref(s, "streakText", streakText); Refs(s, "stamps", stamps);
            Ref(s, "challengeCard", card.gameObject); Ref(s, "challengeWorld", worldPic); Ref(s, "challengeVehicle", carPic); Ref(s, "challengeCoins", coins);
            Ref(s, "challengeTick", done.gameObject); Ref(s, "challengeButton", go.button);
            return root;
        }

        private static GameObject BuildShop()
        {
            var root = ScreenRoot<ShopScreen>("ShopScreen", ShowStyle.Fade, out var full);
            var c = DesignFrameRect(full);
            var s = root.GetComponent<ShopScreen>();
            var back = SkyRoundIcon(c, "BackButton", SpriteSlot.SkyIconBack, TL, new Vector2(106, -106), 124, 78);
            SkyCounter(c, "GemCounter", "GemsText", SpriteSlot.SkyIconGem, 44, 220, new Vector2(-60, -170), out var gems);

            const float w = 142f, h = 166f, gap = 12f;
            var board = SkyShape(c, "Shelf", SpriteSlot.SkyPanel, TL, TL, new Vector2(40, -200), new Vector2(4 * (w + gap) + 36, 4 * (h + gap) + 36)).rectTransform;
            for (int i = 0; i < 16; i++)
            {
                var at = new Vector2(SkyPad + 24 + w * 0.5f + (i % 4) * (w + gap), -(SkyPad + 24 + h * 0.5f + (i / 4) * (h + gap)));
                var plate = SkyShape(board, "Item" + i, SpriteSlot.SkyRow, TL, C, at, new Vector2(w, h), true);
                var b = SkyClickable(plate);
                var frame = SkyShape(plate.transform, "Worn", SpriteSlot.SkyCardFrame, C, C, Vector2.zero, new Vector2(w + 8, h + 8));
                var swatch = ArtImg(plate.transform, "Swatch", SpriteSlot.SkyRound, C, C, new Vector2(0, 20), new Vector2(124, 124));
                var kind = SkyIcon(plate.transform, SpriteSlot.SkyIconPaint, C, new Vector2(0, 22), 62, "Kind");
                var price = Rect("Price", plate.transform); Place(price, BC, BC, new Vector2(0, 8), new Vector2(w, 40));
                SkyIcon(price, SpriteSlot.SkyIconGem, C, new Vector2(-24, 0), 38, "Gem");
                var amount = SkyLabel(price, "Gems", "0", TextStyle.Number, ColorToken.TextPrimary, 32, 18, TextAlignmentOptions.MidlineLeft, C, L, new Vector2(2, 0), new Vector2(60, 38));
                var tick = SkyIcon(plate.transform, SpriteSlot.SkyIconTick, BC, new Vector2(0, 28), 46, "Tick");
                string f = "cells.Array.data[" + i + "]";
                Ref(s, f + ".button", b.button); Ref(s, f + ".swatch", swatch); Ref(s, f + ".kind", kind); Ref(s, f + ".frame", frame.gameObject);
                Ref(s, f + ".price", price.gameObject); Ref(s, f + ".priceText", amount); Ref(s, f + ".tick", tick.gameObject);
            }

            Port(back.rt, TL, C, new Vector2(170, -170), 1.6f);
            Port(board, BC, BC, new Vector2(0, 90), 2.2f);
            PortraitDone(c);
            Ref(s, "backButton", back.button); Ref(s, "gemsText", gems); Ref(s, "shelf", board);
            return root;
        }

        private static GameObject BuildRewardPopup()
        {
            var root = ScreenRoot<RewardPopup>("RewardPopup", ShowStyle.Fade, out var full);
            Dim(root.transform, ColorToken.SkyInk, 0.78f, 0);
            var c = DesignFrameRect(full);
            var s = root.GetComponent<RewardPopup>();

            // A tap beside everything closes the popup once the coins have landed.
            var dim = root.transform.Find("Dim").GetComponent<Image>(); var tap = dim.gameObject.AddComponent<Button>(); tap.targetGraphic = dim; tap.transition = Selectable.Transition.None;

            // The counter stands exactly over the one on Home.
            var hdrL = Group(c, "HeaderLeft");
            var counter = SkyPlate(hdrL, "CoinCounter", SpriteSlot.SkyPill, TL, TL, new Vector2(62, -50), new Vector2(300, 68));
            var counterIcon = ArtImg(counter, "Coin", SpriteSlot.SkyIconCoin, L, C, new Vector2(38, 3), new Vector2(104, 104));
            var counterText = SkyText(counter, "CoinsText", "0", TextStyle.Number, 50, 26, new Vector4(108, 20, 46, 14));

            var group = Rect("Show", c); Place(group, C, C, Vector2.zero, new Vector2(1200, 900));
            var burst = ArtImg(group, "Burst", SpriteSlot.SkyGiftBurst, C, C, new Vector2(0, 150), new Vector2(860, 860)); var burstGroup = burst.gameObject.AddComponent<CanvasGroup>();
            var box = Rect("Gift", group); Place(box, C, C, new Vector2(0, 150), new Vector2(420, 320));
            ArtImg(box, "Box", SpriteSlot.SkyGiftBox, C, C, Vector2.zero, new Vector2(420, 320));
            var lid = ArtImg(box, "Lid", SpriteSlot.SkyGiftLid, C, C, new Vector2(0, 112), new Vector2(424, 265)); var lidGroup = lid.gameObject.AddComponent<CanvasGroup>();
            var mouth = Rect("Mouth", group); Place(mouth, C, C, new Vector2(0, 215), new Vector2(10, 10));

            var line = Rect("Bubbles", group); Place(line, C, C, new Vector2(0, -170), new Vector2(1100, 190));
            var hl = line.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 44; hl.childAlignment = TextAnchor.MiddleCenter; hl.childControlWidth = hl.childControlHeight = false; hl.childForceExpandWidth = hl.childForceExpandHeight = false;
            RectTransform Bubble(string name)
            {
                var b = Rect(name, line); b.sizeDelta = new Vector2(190, 190);
                ArtImg(b, "Round", SpriteSlot.SkyRound, C, C, Vector2.zero, new Vector2(210, 210));
                return b;
            }
            TextMeshProUGUI Amount(RectTransform b) => SkyLabel(b, "Amount", "+0", TextStyle.Number, ColorToken.TextPrimary, 46, 22, TextAlignmentOptions.Center, C, C, new Vector2(0, -46), new Vector2(140, 52));
            var coin = Bubble("Coins"); SkyIcon(coin, SpriteSlot.SkyIconCoin, C, new Vector2(0, 26), 100); var coinText = Amount(coin);
            var gem = Bubble("Gems"); SkyIcon(gem, SpriteSlot.SkyIconGem, C, new Vector2(0, 26), 100); var gemText = Amount(gem);
            var paint = Bubble("Paint"); var swatch = ArtImg(paint, "Swatch", SpriteSlot.SkyRound, C, C, Vector2.zero, new Vector2(150, 150)); SkyIcon(paint, SpriteSlot.SkyIconPaint, C, new Vector2(0, 2), 84);

            // 2x for a film: always the last on the right, with the film tag on its upper right.
            var twice = SkyHit(line, "DoubleButton", C, C, Vector2.zero, new Vector2(190, 190));
            ArtImg(twice.rt, "Round", SpriteSlot.SkyRoundCoral, C, C, Vector2.zero, new Vector2(210, 210));
            SkyLabel(twice.rt, "Label", "2x", TextStyle.Button, ColorToken.TextOnAccent, 84, 40, TextAlignmentOptions.Center, C, C, new Vector2(0, 2), new Vector2(150, 100));
            var ad = SkyShape(twice.rt, "AdTag", SpriteSlot.SkyPill, C, C, new Vector2(70, 74), new Vector2(116, 54)).rectTransform;
            SkyIcon(ad, SpriteSlot.SkyIconFilm, L, new Vector2(44, 1), 52, "Film");
            SkyLabel(ad, "Label", "AD", TextStyle.Button, ColorToken.SkyInk, 28, 16, TextAlignmentOptions.Center, R, C, new Vector2(-46, 1), new Vector2(50, 36));

            var flyers = new Object[12];
            for (int i = 0; i < flyers.Length; i++) { var f = SkyIcon(group, SpriteSlot.SkyCoinTurn0, C, new Vector2(0, 215), 96, "Flyer" + i); f.gameObject.SetActive(false); flyers[i] = f; }

            Port(counter, TL, TL, new Vector2(70, -80), 1.7f);
            Port(group, new Vector2(0.5f, 0.55f), C, Vector2.zero, 1.6f);
            PortraitDone(c);
            Ref(s, "box", box); Ref(s, "lid", lid.rectTransform); Ref(s, "lidGroup", lidGroup); Ref(s, "burst", burstGroup); Ref(s, "mouth", mouth); Refs(s, "flyers", flyers);
            Ref(s, "coinBubble", coin.gameObject); Ref(s, "coinText", coinText); Ref(s, "gemBubble", gem.gameObject); Ref(s, "gemText", gemText);
            Ref(s, "paintBubble", paint.gameObject); Ref(s, "paintSwatch", swatch); Ref(s, "doubleButton", twice.button);
            Ref(s, "counter", counter.gameObject); Ref(s, "counterIcon", counterIcon.rectTransform); Ref(s, "counterText", counterText); Ref(s, "tapToClose", tap);
            return root;
        }
    }
}
