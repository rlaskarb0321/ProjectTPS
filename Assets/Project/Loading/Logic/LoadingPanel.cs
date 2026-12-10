using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace ProjectTPS.Loading
{
    // LoadingManager 전용 로딩 패널. CanvasGroup의 alpha를 DOTween으로 Fade한다.
    [RequireComponent(typeof(CanvasGroup))]
    public class LoadingPanel : MonoBehaviour
    {
        [SerializeField] private LoadingFadeData fadeData;

        [Tooltip("시작할 때 화면을 가린 상태로 둔다. 첫 World 진입 전 빈 화면이 보이지 않게 한다.")]
        [SerializeField] private bool startCovered = true;

        private CanvasGroup canvasGroup;
        private Tween currentTween;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            SetCovered(startCovered);

            if (fadeData == null)
                Debug.LogError("[LoadingPanel] Loading Fade Data가 지정되지 않았습니다.", this);
        }

        // 패널을 나타나게 해서 화면을 가린다.
        public UniTask FadeOutAsync(CancellationToken ct)
        {
            canvasGroup.blocksRaycasts = true;
            return FadeAsync(1f, fadeData.FadeOutDuration, fadeData.FadeOutEase, ct);
        }

        // 패널을 사라지게 해서 World를 보여 준다.
        public async UniTask FadeInAsync(CancellationToken ct)
        {
            await FadeAsync(0f, fadeData.FadeInDuration, fadeData.FadeInEase, ct);
            canvasGroup.blocksRaycasts = false;
        }

        private async UniTask FadeAsync(float targetAlpha, float duration, Ease ease, CancellationToken ct)
        {
            currentTween?.Kill();
            currentTween = canvasGroup
                .DOFade(targetAlpha, duration)
                .SetEase(ease)
                .SetUpdate(fadeData.IgnoreTimeScale)
                .SetLink(gameObject);

            // 취소되면 Tween을 멈춘다. AsyncWaitForCompletion은 완료되거나 Kill되면 끝난다.
            using (ct.Register(() => currentTween?.Kill()))
            {
                await currentTween.AsyncWaitForCompletion();
            }

            ct.ThrowIfCancellationRequested();
        }

        private void SetCovered(bool covered)
        {
            canvasGroup.alpha = covered ? 1f : 0f;
            canvasGroup.blocksRaycasts = covered;
        }
    }
}
