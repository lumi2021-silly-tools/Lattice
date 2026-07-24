using Lattice;
using Lattice.Core;
using Lattice.Core.Nodes;
using Lattice.Core.Servers;

Engine.Bootstrap(
    new LoggerServer(),
    new SystemServer(),
    new RenderServer()
);

var window = new Window();
Engine.Root.AddChild(window);

while (window.IsOpen) Engine.SystemServer.Tick();
