using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectTPS.Loading
{
    public class LoadingCanvasManager : MonoBehaviour
    {
        [SerializeField] private RawImage background;
        [SerializeField] private float fadeDuration = 1.5f;

        public UniTask FadeInAsync(CancellationToken ct)
        {
            return FadeAsync(1f, ct);
        }

        public UniTask FadeOutAsync(CancellationToken ct)
        {
            return FadeAsync(0f, ct);
        }

        private async UniTask FadeAsync(float targetAlpha, CancellationToken ct)
        {
            if (Mathf.Approximately(background.color.a, targetAlpha))
                return;

            background.DOKill();
            await background.DOFade(targetAlpha, fadeDuration).ToUniTask(cancellationToken: ct);
        }
    }
}
