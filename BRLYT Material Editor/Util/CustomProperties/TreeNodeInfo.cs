using System.ComponentModel;

public class TreeNodeInfo
{
    [Category("Node Info")]
    [DisplayName("Count")]
    public int ChildCount { get; }

    public TreeNodeInfo(int childCount)
    {
        this.ChildCount = childCount;
    }
}