using System.Collections.Concurrent;

namespace MechWarrior5.SaveEditor.UiHost;

/// <summary>
/// The one thread the view models live on, standing in for WPF's dispatcher: they are not thread-safe, and their awaits
/// resume here through its <see cref="SynchronizationContext"/>.
/// </summary>
public sealed class EditorThread : IDisposable
{
    private readonly BlockingCollection<Action> _work = [];
    private readonly Thread _thread;
    private readonly Action _settled;
    private readonly Action<Exception> _failed;

    /// <param name="settled">Runs on the thread whenever it has caught up with its work.</param>
    /// <param name="failed">Runs on the thread for an exception nothing awaited (an async command's, for one).</param>
    public EditorThread(Action settled, Action<Exception> failed)
    {
        _settled = settled;
        _failed = failed;
        _thread = new Thread(Run) { IsBackground = true, Name = "Editor" };
        _thread.Start();
    }

    /// <summary>Runs <paramref name="work"/> on the thread and returns what it returned or threw.</summary>
    public Task<T> Call<T>(Func<T> work)
    {
        var done = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        var queued = Post(() =>
        {
            try
            {
                done.SetResult(work());
            }
            catch (Exception e)
            {
                done.SetException(e);
            }
        });
        return queued ? done.Task : throw new HostMethodException(JsonRpcErrorCodes.HostUnavailable, "The editor is closing.");
    }

    /// <summary>Lets the work already queued (a save being written) finish, then ends the thread.</summary>
    public void Dispose()
    {
        _work.CompleteAdding();
        if (_thread.Join(TimeSpan.FromSeconds(15)))
        {
            _work.Dispose();
        }
    }

    /// <summary>False once the thread is closing: a late timer or worker has nothing left to update.</summary>
    private bool Post(Action work)
    {
        try
        {
            _work.Add(work);
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private void Run()
    {
        SynchronizationContext.SetSynchronizationContext(new Context(this));
        foreach (var work in _work.GetConsumingEnumerable())
        {
            try
            {
                work();
            }
            catch (Exception e)
            {
                _failed(e);
            }

            if (_work.Count == 0)
            {
                _settled();
            }
        }
    }

    private sealed class Context(EditorThread thread) : SynchronizationContext
    {
        public override void Post(SendOrPostCallback d, object? state) => thread.Post(() => d(state));

        public override void Send(SendOrPostCallback d, object? state) => throw new NotSupportedException("Post to the editor thread instead.");

        public override SynchronizationContext CreateCopy() => this;
    }
}
