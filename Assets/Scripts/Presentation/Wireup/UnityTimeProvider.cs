using System;
using UnityEngine;
using ClashTico.Application.Services;

namespace ClashTico.Presentation.Wireup
{
    public class UnityTimeProvider : ITimeProvider
    {
        public float DeltaTime => Time.deltaTime;
        public float TotalTime => Time.unscaledTime;
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
