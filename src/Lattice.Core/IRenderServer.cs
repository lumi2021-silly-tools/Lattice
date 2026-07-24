using Lattice.Core.Nodes;

namespace Lattice.Core;

public interface IRenderServer
{
    public void Initialize();
    
    public string Name { get; }

    public IWindowSurface CreateSurface(Window win);

    interface IWindowSurface;
}
