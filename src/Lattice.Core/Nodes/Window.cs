using Lattice.Core.Servers;

namespace Lattice.Core.Nodes;

public class Window : Viewport, ISystemServer.IWindowHandler
{
    public bool IsOpen { get; private set; } = false;
    private bool _isContextWorking = false;
    
    override protected void OnTreeEntered()
    {
        base.OnTreeEntered();
        CreateContext();
        IsOpen = true;
    }

    override protected void OnTreeExited()
    {
        base.OnTreeExited();
        DestroyContext();
        IsOpen = false;
    }

    private void CreateContext()
    {
        if (_isContextWorking) return;
        _isContextWorking = true;
        Engine.SystemServer.OpenNativeWindow(this);
        Engine.RenderServer.CreateSurface(this);
    }
    private void DestroyContext()
    {
        if (!_isContextWorking) return;
        _isContextWorking = false;
        Engine.SystemServer.CloseNativeWindow(this);
    }
    
    void ISystemServer.IWindowHandler.Process(double delta)
    {
        if (!IsOpen && _isContextWorking)
        {
            DestroyContext();
            return;
        }
        
    }
    void ISystemServer.IWindowHandler.Draw(double delta)
    {
        
    }
    void ISystemServer.IWindowHandler.CloseButtonPressed() => IsOpen = false;
}
