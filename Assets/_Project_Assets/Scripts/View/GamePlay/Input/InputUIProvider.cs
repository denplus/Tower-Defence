using System;
using System.Collections.Generic;
using Scripts.Services.Analytics;
using Scripts.Services.UnitFactory;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace Scripts.View.GamePlay.Input
{
    public class InputUIProvider : MonoBehaviour, IInputProvider
    {
        [Inject] private IUnitFactoryService _unitFactoryService;
        [Inject] private IAnalyticsService _analyticsService;
        
        private void Start()
        {
            _unitFactoryService.TryGetUnit<Object>();
            _analyticsService.SendEvent("PlayerCollectDiamond", new Dictionary<string, string>());
        }
    }
}