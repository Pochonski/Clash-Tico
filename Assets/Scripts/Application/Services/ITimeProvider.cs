using System;

namespace ClashTico.Application.Services
{
    public interface ITimeProvider
    {
        float DeltaTime { get; }
        float TotalTime { get; }
        DateTime UtcNow { get; }
    }
}
