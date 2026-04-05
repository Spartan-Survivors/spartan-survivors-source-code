using System.Collections.Concurrent;

namespace BathrobeCore.Helpers
{
    public class Dispatcher
    {
        private readonly ConcurrentQueue<Action> _workQueue = new ConcurrentQueue<Action>();

        public void Invoke(Action action)
        {
            _workQueue.Enqueue(action);
        }

        public void WorkOnce()
        {
            if (_workQueue.TryPeek(out var action))
            {
                action.Invoke();
                _workQueue.TryDequeue(out _); // Delete
            }
        }

        public void WorkLoop()
        {
            while (_workQueue.TryDequeue(out var action))
            {
                action.Invoke();
            }
        }

        public bool IsEmpty()
        {
            return _workQueue.IsEmpty;
        }

        public int Count => _workQueue.Count;
    }
}
