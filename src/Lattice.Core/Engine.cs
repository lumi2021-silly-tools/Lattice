using Lattice.Core.Nodes;
using Lattice.Core.Servers;

namespace Lattice.Core;

public static class Engine
{
    public static ILoggerServer LoggerServer { get; private set; } = null!;
    public static ISystemServer SystemServer { get; private set; } = null!;
    public static IRenderServer RenderServer { get; private set; } = null!;
    public static TreeRoot Root { get; private set; } = null!;
    
    public static void Bootstrap(
        ILoggerServer loggerServerImpl,
        ISystemServer systemServerImpl,
        IRenderServer renderServerImpl
    )
    {
        Root = new TreeRoot();
        
        LoggerServer = loggerServerImpl;
        SystemServer = systemServerImpl;
        RenderServer = renderServerImpl;
        
        loggerServerImpl.Initialize();
        systemServerImpl.Initialize();
        renderServerImpl.Initialize();
    }
    
    public class TreeRoot : Node;
}
