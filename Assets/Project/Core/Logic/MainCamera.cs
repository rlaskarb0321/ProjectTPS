using System;
using UnityEngine;

namespace ProjectTPS.Core
{
    public class MainCamera : MonoBehaviour, IGlobalInstance
    {
        private Camera mainCam;
        
        public Camera MainCam { get => mainCam; }
        
        private void Awake()
        {
            mainCam = GetComponent<Camera>();
            
            Global.Register(this);
        }

        private void OnDestroy()
        {
            Global.Unregister(this);
        }
    }
}
