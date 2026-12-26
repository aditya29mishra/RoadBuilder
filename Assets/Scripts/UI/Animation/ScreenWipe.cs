using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>The rules of a cover without the picture: one action at a time, run exactly once, and a failing action never leaves the cover closed.</summary>
    public sealed class WipeGate
    {
        private Action _action;

        public bool Covering { get; private set; }

        public bool TryBegin(Action whenCovered)
        {
            if (Covering) return false;
            Covering = true; _action = whenCovered;
            return true;
        }

        /// <summary>The screen is hidden: run the action and open the gate again.</summary>
        public void Finish()
        {
            if (!Covering) return;
            var action = _action; _action = null;
            ScreenNav.Covered = true;
            try { action?.Invoke(); }
            catch (Exception e) { Debug.LogException(e); }
            finally { ScreenNav.Covered = false; Covering = false; }
        }

        /// <summary>Forget a cover that can no longer finish (the overlay was switched off).</summary>
        public void Drop() { _action = null; Covering = false; }
    }

    /// <summary>
    /// The signature transition: a wide painted road stroke sweeps across with the brush at its tip, the screen changes behind it, and the stroke leaves
    /// on the other side. Takes taps only while covering. Stepped by hand and not by a tween, so a long loading frame cannot swallow it and nothing can kill it half way.
    /// </summary>
    public class ScreenWipe : MonoBehaviour, IScreenWipe
    {
        [SerializeField] private CanvasGroup group;
        [Tooltip("Carries the stroke and the brush; the only thing that moves.")]
        [SerializeField] private RectTransform mover;
        [SerializeField] private Image stroke;
        [SerializeField] private RectTransform brush;
        [Tooltip("The part of the stroke picture without any gap, in shares of the picture (measured by the builder).")]
        [SerializeField] private Rect solid = new Rect(0.04f, 0.11f, 0.92f, 0.78f);

        private const float LongestStep = 0.05f;

        private readonly WipeGate _gate = new WipeGate();
        private Coroutine _run;
        private float _startX, _coveredX, _leaveX, _endX;

        private void Awake() { Rest(); }
        private void OnEnable() { ScreenNav.Register(this); }

        private void OnDisable()
        {
            ScreenNav.Unregister(this);
            _run = null;
            _gate.Drop();
            Rest();
        }

        public void Cover(Action whenCovered)
        {
            if (!_gate.TryBegin(whenCovered)) return;
            if (!isActiveAndEnabled) { _gate.Finish(); return; }
            if (_run != null) StopCoroutine(_run);          // still leaving from the last one: start over
            group.blocksRaycasts = true;
            Layout();
            MoveTo(_startX);
            mover.gameObject.SetActive(true);
            _run = StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            var motion = UIMotionSO.Load();
            for (float t = 0f; t < motion.wipeCover; t += Step())
            {
                MoveTo(DOVirtual.EasedValue(_startX, _coveredX, t / motion.wipeCover, Ease.InOutSine));
                yield return null;
            }
            MoveTo(_coveredX);
            yield return null;                              // one full frame closed before the screen behind changes
            _gate.Finish();
            group.blocksRaycasts = false;
            for (float t = 0f; t < motion.wipeReveal; t += Step())
            {
                MoveTo(DOVirtual.EasedValue(_leaveX, _endX, t / motion.wipeReveal, Ease.InOutSine));
                yield return null;
            }
            _run = null;
            Rest();
        }

        private static float Step() { return Mathf.Min(Time.unscaledDeltaTime, LongestStep); }

        private void MoveTo(float x) { mover.anchoredPosition = new Vector2(x, 0f); }

        private void Rest()
        {
            if (group != null) group.blocksRaycasts = false;
            if (mover != null) mover.gameObject.SetActive(false);
        }

        /// <summary>Sizes the stroke for this screen shape and works out the four stops of the mover.</summary>
        private void Layout()
        {
            var motion = UIMotionSO.Load();
            var view = ((RectTransform)transform).rect.size;
            float aspect = stroke.sprite != null ? stroke.sprite.rect.width / stroke.sprite.rect.height : 3f;
            var size = MotionMath.StrokeSize(view, solid, aspect, motion.wipeOverscan, motion.wipeMaxSqueeze);
            var rt = stroke.rectTransform;
            rt.sizeDelta = size;
            rt.anchoredPosition = new Vector2(0f, (0.5f - solid.center.y) * size.y);

            float half = view.x * (0.5f + motion.wipeOverscan), solidLeft = (solid.xMin - 0.5f) * size.x, solidRight = (solid.xMax - 0.5f) * size.x;
            float brushWidth = 0f;
            if (brush != null)
            {
                float h = view.y * motion.wipeBrushHeight, drawn = Mathf.Max(1f, brush.rect.height);
                brushWidth = h * brush.rect.width / drawn;
                brush.localScale = Vector3.one * (h / drawn);
                brush.anchoredPosition = new Vector2((solidRight + size.x * 0.5f) * 0.5f, 0f);
            }
            _startX = -view.x * 0.5f - size.x * 0.5f - brushWidth * 0.6f;
            _coveredX = half - solidRight;
            _leaveX = -half - solidLeft;                    // the stroke is longer than the screen: skip the rest of it while nothing else is visible
            _endX = view.x * 0.5f + size.x * 0.5f;
        }
    }
}
