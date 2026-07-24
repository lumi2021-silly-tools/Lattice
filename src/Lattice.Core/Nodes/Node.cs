namespace Lattice.Core.Nodes;

public abstract class Node
{
    public NodeId Nid { get; init; } = ResourceAllocator.AllocateNode();
    
    public event Action TreeEntered = null!;
    public event Action TreeExited = null!;
    
    public Node Parent { get; private set; } = null!;
    private List<Node> _children = [];
    public Node[] Children => [.._children];
    
    private void Unparent()
    {
        Parent?.RemoveChild(this);
        Parent = null!;
    }
    public void AddChild(Node child)
    {
        if (child.Parent == this) return;
        Unparent();
        _children.Add(child);
        Parent = this;
        
        // Events
        child.OnTreeEntered();
        child.TreeEntered?.Invoke();
    }
    public void RemoveChild(Node child)
    {
        if (child.Parent != this) throw new Exception("Cannot remove child node from another parent");
        child.Unparent();
        // Events
        child.OnTreeExited();
        child.TreeExited?.Invoke();
    }

    protected virtual void OnTreeEntered() {}
    protected virtual void OnTreeExited() {}
    
    public override string ToString() => $"{GetType().Name}@{Nid.Value}";
}
