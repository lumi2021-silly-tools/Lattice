namespace Lattice.RenderServer_VkImpl;

public class DeletionQueue
{
    private struct PendingResource
    {
        public Action CleanupAction;
        public ulong TargetFrame;
    }

    private readonly Queue<PendingResource> _queue = new();
    private ulong _currentFrameCount = 0;
    private readonly uint _maxFramesInFlight;

    public DeletionQueue(uint maxFramesInFlight = 2)
    {
        _maxFramesInFlight = maxFramesInFlight;
    }
    
    public void Push(Action cleanupAction)
    {
        _queue.Enqueue(new PendingResource
        {
            CleanupAction = cleanupAction,
            TargetFrame = _currentFrameCount + _maxFramesInFlight 
        });
    }
    
    public void Update()
    {
        _currentFrameCount++;
        
        while (_queue.Count > 0 && _queue.Peek().TargetFrame <= _currentFrameCount)
        {
            var item = _queue.Dequeue();
            item.CleanupAction?.Invoke();
        }
    }
    
    public void FlushAll()
    {
        while (_queue.Count > 0)
        {
            var item = _queue.Dequeue();
            item.CleanupAction?.Invoke();
        }
    }
}
