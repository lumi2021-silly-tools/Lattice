using System.Runtime.CompilerServices;
using Lattice.Core;
using Silk.NET.Core.Contexts;
using Silk.NET.Core.Native;
using Silk.NET.Maths;
using Silk.NET.SDL;
using Silk.NET.Windowing;

using SilkWin = Silk.NET.Windowing.Window;
using Window = Silk.NET.SDL.Window;
using WinHandler = Lattice.Core.ISystemServer.IWindowHandler;

namespace Lattice;

public unsafe class SystemServer : ISystemServer
{
    private bool _initialized;
    
    public Sdl SdlApi;
    public Dictionary<WinHandler, IWindow> Windows = new();
    
    public void Initialize()
    {
        if (_initialized) return;
        _initialized = true;
        
        SdlApi = Sdl.GetApi();
        Engine.LoggerServer.Debug("SDL System server initialized");        
    }

    public void Tick()
    {
        foreach (var i in Windows.Values)
        {
            i.DoEvents();
            i.DoUpdate();
        }

        foreach (var i in Windows.Values)
            i.DoRender();
    }
    
    public void OpenNativeWindow(WinHandler window)
    {
        if (Windows.ContainsKey(window)) throw new Exception($"Window '{window}' already registered");
        
        var options = WindowOptions.DefaultVulkan with
        {
            Size = new Vector2D<int>(800, 600),
            Title = "VoxelGame",
            ShouldSwapAutomatically = false,
        };

        var win = SilkWin.Create(options);
        Windows.Add(window, win);

        win.Update += (delta) =>
        {
            win.DoEvents();
            window.Process(delta);
        };
        
        win.Render  += window.Draw;
        win.Closing += window.CloseButtonPressed;
        
        win.Initialize();
        win.Center();
    }
    public void CloseNativeWindow(WinHandler window)
    {
        if (!Windows.Remove(window, out var win)) throw new Exception($"Window '{window}' not registered");
        win.Close();
        win.Dispose();
    }


    #region Vulkan
    
    public IVkSurface VulkanGetSurface(WinHandler window)
    {
        if (!Windows.TryGetValue(window, out var w)) throw new Exception($"Window '{window}' not registered");
        return w.VkSurface!;
    }
    #endregion
}
