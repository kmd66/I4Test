namespace I4Test.Core.Application.Helper;

public sealed class ReadingsProcessingLock : IDisposable
{
    public SemaphoreSlim Semaphore { get; } = new(initialCount: 1, maxCount: 1);

    public void Dispose() => Semaphore.Dispose();
}

