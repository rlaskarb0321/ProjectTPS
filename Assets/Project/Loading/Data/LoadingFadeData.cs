using DG.Tweening;
using UnityEngine;

namespace ProjectTPS.Loading
{
    // 로딩 패널 Fade 연출 값.
    // Fade Out = 패널이 나타나 화면을 가림, Fade In = 패널이 사라져 World가 보임.
    [CreateAssetMenu(
        fileName = "Loading Fade Data",
        menuName = "ProjectTPS/Data/Loading Fade Data")]
    public class LoadingFadeData : ScriptableObject
    {
        [Header("Fade Out (화면 가리기)")]
        [Min(0f)] [SerializeField] private float fadeOutDuration = 0.4f;
        [SerializeField] private Ease fadeOutEase = Ease.OutQuad;

        [Header("Fade In (화면 보이기)")]
        [Min(0f)] [SerializeField] private float fadeInDuration = 0.6f;
        [SerializeField] private Ease fadeInEase = Ease.InQuad;

        [Header("공통")]
        [Tooltip("Time.timeScale의 영향을 받지 않는다 (일시정지 중에도 연출 진행)")]
        [SerializeField] private bool ignoreTimeScale = true;

        public float FadeOutDuration => fadeOutDuration;
        public Ease FadeOutEase => fadeOutEase;
        public float FadeInDuration => fadeInDuration;
        public Ease FadeInEase => fadeInEase;
        public bool IgnoreTimeScale => ignoreTimeScale;
    }
}
