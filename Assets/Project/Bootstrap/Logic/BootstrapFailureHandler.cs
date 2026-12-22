using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    // Bootstrap 실패를 사용자에게 알린다. 지금은 로그만, 나중에 예외 팝업으로 바꾼다.
    public class BootstrapFailureHandler : MonoBehaviour
    {
        public void Handle(string reason, Object context)
        {
            Debug.LogError($"[Bootstrap 실패] {reason}", context);
            // TODO: 예외 팝업
        }
    }
}
