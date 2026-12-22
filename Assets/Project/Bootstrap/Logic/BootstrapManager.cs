using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ProjectTPS.Bootstrap
{
    public class BootstrapManager : MonoBehaviour
    {
        // Bootstrap 초기 작업
        [SerializeField] private BootstrapParticipantBase[] participants;
        
        // Bootstrap 완료 후 작업
        [SerializeField] private PostBootstrapProcessBase[] postBootstraps;
        
        private BootstrapFailureHandler failureHandler;

        private async UniTaskVoid Start()
        {
            bool isCanceled;
            bool succeeded;

            for (int i = 0; i < participants.Length; i++)
            {
                BootstrapParticipantBase participant = participants[i];
                if (participant == null)
                {
                    failureHandler.Handle($"Participants[{i}]가 비어 있습니다.", this);
                    return;
                }

                (isCanceled, succeeded) = await participant.InitializeAsync(destroyCancellationToken).SuppressCancellationThrow();

                if (isCanceled)
                    return;

                if (succeeded == false)
                {
                    failureHandler.Handle($"{participant.GetType().Name} 초기화 실패", participant);
                    return;
                }
            }

            Debug.Log("[BootstrapManager] Bootstrap 완료", this);

            for (int i = 0; i < postBootstraps.Length; i++)
            {
                PostBootstrapProcessBase postBootstrap = postBootstraps[i];
                if (postBootstrap == null)
                {
                    failureHandler.Handle($"PostBootstrap[{i}]가 비어 있습니다.", this);
                    return;
                }

                (isCanceled, succeeded) = await postBootstrap.InitializePostBootAsync(destroyCancellationToken).SuppressCancellationThrow();

                if (isCanceled)
                    return;

                if (succeeded == false)
                {
                    failureHandler.Handle($"{postBootstrap.GetType().Name} 실행 실패", postBootstrap);
                    return;
                }
            }
        }

        private void Awake()
        {
            failureHandler = GetComponent<BootstrapFailureHandler>();
        }
    }
}
