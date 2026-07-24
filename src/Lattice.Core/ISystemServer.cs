using Lattice.Core.Backend;
using Lattice.Core.Nodes;
using Silk.NET.Core.Contexts;

namespace Lattice.Core;

public interface ISystemServer
{
    public void Initialize();
    
    public void Tick();
    
    public void OpenNativeWindow(IWindowHandler window);
    public void CloseNativeWindow(IWindowHandler window);
    
    public IVkSurface VulkanGetSurface(IWindowHandler window);
    
    public interface IWindowHandler
    {
        void Process(double delta);
        void Draw(double delta);
        void CloseButtonPressed();
    }
}
