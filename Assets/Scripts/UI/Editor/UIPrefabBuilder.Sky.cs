using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI.Editor
{
    /// <summary>Clear Sky building blocks shared by every screen. Sizes and positions always mean the visible plate; shadow margins are added here.</summary>
    public static partial class UIPrefabBuilder
    {
        private const float CoralH = 212f, CreamH = 152f, PillH = 68f, YellowH = 52f;      // drawn heights of the round-ended plates

        private static bool HasShadow(SpriteSlot s)
        {
            switch (s)
            {
                case SpriteSlot.SkyRow: case SpriteSlot.SkyCardFrame: case SpriteSlot.SkyCardWindow: case SpriteSlot.SkyTrack:
                case SpriteSlot.SkyBarBlue: case SpriteSlot.SkyBarYellow: case SpriteSlot.SkyPipOn: case SpriteSlot.SkyPipOff: return false;
                default: return true;
            }
        }

        private static float NativeHeight(SpriteSlot s)
        {
            switch (s)
            {
                case SpriteSlot.SkyButtonCoral: case SpriteSlot.SkyButtonOff: case SpriteSlot.SkyButtonCalm: return CoralH;
                case SpriteSlot.SkyButtonCream: return CreamH;
                case SpriteSlot.SkyPill: return PillH;
                case SpriteSlot.SkyPillYellow: return YellowH;
                default: return 0f;                        // panels, rows and cards keep their corner size
            }
        }

        /// <summary>A sliced plate. Round-ended plates scale their corners with the height, so they stay round at any size.</summary>
        private static Image SkyShape(Transform parent, string name, SpriteSlot slot, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, bool tap = false)
        {
            var img = Img(parent, name, slot, ColorToken.Tint, 1f, tap);
            float native = NativeHeight(slot), m = native > 0f ? native / size.y : 1f, pad = HasShadow(slot) ? SkyPad / m : 0f;
            img.pixelsPerUnitMultiplier = m;
            Place(img.rectTransform, anchor, pivot, pos + (pivot * 2f - Vector2.one) * pad, size + Vector2.one * (pad * 2f));
            return img;
        }

        /// <summary>A round-ended button. <paramref name="room"/> keeps the label clear of icons on the left and right.</summary>
        private static Btn SkyBtn(Transform parent, string name, SpriteSlot slot, string label, float fontSize, ColorToken fg,
            Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, float roomLeft = 0f, float roomRight = 0f)
        {
            var img = SkyShape(parent, name, slot, anchor, pivot, pos, size, true);
            var b = SkyClickable(img);
            if (label != null)
            {
                float pad = SkyPad * size.y / NativeHeight(slot), side = pad + size.y * 0.26f;
                b.label = SkyText(img.transform, "Label", label, TextStyle.Button, fontSize, fontSize * 0.45f,
                    new Vector4(side + roomLeft, pad + size.y * 0.15f, side + roomRight, pad + size.y * 0.08f), fg);
            }
            return b;
        }

        private static Image SkyIcon(Transform parent, SpriteSlot icon, Vector2 anchor, Vector2 pos, float size, string name = "Icon")
            => ArtImg(parent, name, icon, anchor, C, pos, new Vector2(size, size));

        private static TextMeshProUGUI SkyLabel(Transform parent, string name, string value, TextStyle style, ColorToken token, float max, float min,
            TextAlignmentOptions align, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var t = Label(parent, name, value, style, token, max, align);
            AutoFit(t, min, max);
            Place(t.rectTransform, anchor, pivot, pos, size);
            return t;
        }

        /// <summary>Pale veil over the live world, behind full-screen boards. It bleeds past the safe area.</summary>
        private static void SkyVeil(Transform content, float alpha)
        {
            var img = Img(content, "Veil", SpriteSlot.None, ColorToken.SkyVeil, alpha, raycast: true);
            Stretch(img.rectTransform, -400, -400, -400, -400);
        }

        /// <summary>Back button and title plate at the top left, the same on every menu.</summary>
        private static Btn SkyHeader(Transform header, string title, out TextMeshProUGUI titleLabel)
        {
            var back = SkyRoundButton(header, "BackButton", SpriteSlot.SkyIconBack, null, TL, new Vector2(106, -106), 78, out _);
            var plate = SkyShape(header, "TitlePlate", SpriteSlot.SkyButtonCream, TL, L, new Vector2(196, -106), new Vector2(430, 96));
            titleLabel = SkyText(plate.transform, "Title", title, TextStyle.Title, 54, 28, new Vector4(48, 22, 48, 16));
            Port(back.rt, TL, C, new Vector2(170, -170), 1.6f);
            Port(plate.rectTransform, TL, L, new Vector2(300, -170), 1.5f);
            return back;
        }

        /// <summary>Counter pill at the top right: an icon over its left end and a number.</summary>
        private static RectTransform SkyCounter(Transform header, string name, string textName, SpriteSlot icon, float right, float width, Vector2 portrait, out TextMeshProUGUI text)
        {
            var pill = SkyShape(header, name, SpriteSlot.SkyPill, TR, R, new Vector2(-right, -106), new Vector2(width, 68));
            SkyIcon(pill.transform, icon, L, new Vector2(40, 3), 92);
            text = SkyText(pill.transform, textName, "0", TextStyle.Number, 44, 24, new Vector4(94, 20, 40, 14));
            Port(pill.rectTransform, TR, R, portrait, 1.5f);
            return pill.rectTransform;
        }

        // ---- partial rebuilds ----
        private static void Rebuild(string what, System.Action build)
        {
            _scene = EditorSceneManager.NewPreviewScene();
            try { _port.Clear(); build(); }
            finally { EditorSceneManager.ClosePreviewScene(_scene); }
            AssetDatabase.SaveAssets();
            MotionPrefabBuilder.Reapply();
            Debug.Log("[UIPrefabBuilder] rebuilt: " + what);
        }

        [MenuItem("Road Builder/UI/Build Garage and Worlds Only")]
        public static void BuildGarageWorldsOnly() => Rebuild("cards, Garage, Worlds", () =>
        {
            var card = SaveComponent<CollectionCard>(BuildCard(), "CollectionCard");
            Save(BuildWorlds(card), "WorldsScreen");
            Save(BuildGarage(card), "GarageScreen");
        });

        [MenuItem("Road Builder/UI/Build Race Screens Only")]
        public static void BuildRaceOnly() => Rebuild("HUD, Pause, Result", () =>
        {
            Save(BuildHud(), "HudScreen"); Save(BuildPause(), "PauseScreen"); Save(BuildResult(), "ResultScreen");
        });

        [MenuItem("Road Builder/UI/Build Menu Boards Only")]
        public static void BuildBoardsOnly() => Rebuild("Calendar, Shop, Reward popup, Settings, Collection", () =>
        {
            var card = AssetDatabase.LoadAssetAtPath<GameObject>(ComponentsDir + "/CollectionCard.prefab").GetComponent<CollectionCard>();
            var tab = SaveComponent<CollectionTab>(BuildTab(), "CollectionTab");
            Save(BuildCalendar(), "CalendarScreen"); Save(BuildShop(), "ShopScreen"); Save(BuildRewardPopup(), "RewardPopup");
            Save(BuildSettings(), "SettingsScreen"); Save(BuildLegal(), "LegalScreen"); Save(BuildCollection(card, tab), "CollectionScreen");
        });
    }
}
