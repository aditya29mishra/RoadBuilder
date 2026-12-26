using DG.Tweening;
using UnityEngine;

namespace RoadBuilderGame.UI
{
    /// <summary>Throws the star and paper pictures it already holds out from its centre once, then hides them. One tween moves them all; nothing is created.</summary>
    public class ConfettiBurst : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform[] pieces;

        private Tween _tween;
        private float _t;

        public void Play()
        {
            _tween?.Kill();
            gameObject.SetActive(true);
            Step(0f);
            _tween = DOTween.To(() => _t, Step, 1f, UIMotionSO.Load().confettiTime).SetEase(Ease.Linear).Own(gameObject).OnComplete(Hide);
        }

        public void Stop() { _tween?.Kill(); Hide(); }

        private void Hide() { _tween = null; gameObject.SetActive(false); }

        private void Step(float t)
        {
            _t = t;
            var motion = UIMotionSO.Load();
            group.alpha = Mathf.Clamp01((1f - t) / 0.35f);
            for (int i = 0; i < pieces.Length; i++)
            {
                pieces[i].anchoredPosition = MotionMath.BurstOffset(i, pieces.Length, t, motion.confettiReach, motion.confettiFall);
                pieces[i].localEulerAngles = new Vector3(0f, 0f, (i % 2 == 0 ? 1f : -1f) * motion.confettiSpin * t + i * 47f);
            }
        }
    }
}
