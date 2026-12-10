using System;
using ProjectTPS.Core;
using UnityEngine;

namespace ProjectTPS.Hub
{
    public class HubWorldManager : MonoBehaviour, IWorldMode
    {
        public string WorldModeName { get => "Hub World"; }

        private void Awake()
        {
            
        }
    }
}
