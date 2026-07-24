using Lattice.Core;
using Lattice.Core.Nodes;
using Lattice.RenderServer_VkImpl;
using Lattice.RenderServer_VkImpl.Resources;

namespace Lattice;

public unsafe class RenderServer : IRenderServer
{
    private bool _initialized;
    
    public string Name => "Vulkan";
    
    public void Initialize()
    {
        if (_initialized) return;
        _initialized = true;
        
        Vulkan.Init();
        Engine.LoggerServer.Debug("Vulkan Render server initialized");
    }
    
    public IRenderServer.IWindowSurface CreateSurface(Window win)
    {
        var surface = Engine.SystemServer.VulkanGetSurface(win);
        return new VkSurface(surface);
    }
}
