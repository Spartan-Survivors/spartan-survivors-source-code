using System;
using System.Collections.Concurrent;

namespace SpartanSurvivors.Tool.Utilities
{
    public class Dispatcher
    {
        private readonly ConcurrentQueue<Action> _workQueue = new ConcurrentQueue<Action>();

        public void Invoke(Action action)
        {
            _workQueue.Enqueue(action);
        }

        public void WorkLoop()
        {
            while (_workQueue.TryDequeue(out var action))
            {
                action.Invoke();
            }
        }
    }
}
