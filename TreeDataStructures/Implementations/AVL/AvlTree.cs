using TreeDataStructures.Core;

namespace TreeDataStructures.Implementations.AVL;

public class AvlTree<TKey, TValue> : BinarySearchTreeBase<TKey, TValue, AvlNode<TKey, TValue>>
    where TKey : IComparable<TKey>
{
    protected override AvlNode<TKey, TValue> CreateNode(TKey key, TValue value)
        => new AvlNode<TKey, TValue>(key, value);

    protected override void OnNodeAdded(AvlNode<TKey, TValue> newNode)
    {
        BalanceUp(newNode.Parent);
    }

    protected override void RemoveNode(AvlNode<TKey, TValue> node)
    {
        AvlNode<TKey, TValue>? parent = node.Parent;

        if (node.Left == null)
        {
            Transplant(node, node.Right);
            BalanceUp(parent);
            OnNodeRemoved(parent, node.Right);
        }
        else if (node.Right == null)
        {
            Transplant(node, node.Left);
            BalanceUp(parent);
            OnNodeRemoved(parent, node.Left);
        }
        else
        {
            AvlNode<TKey, TValue> minimal = node.Right;
            while (minimal.Left != null)
                minimal = minimal.Left;

            AvlNode<TKey, TValue>? minimalParent = minimal.Parent;

            if (minimalParent != node)
            {
                Transplant(minimal, minimal.Right);
                BalanceUp(minimalParent);
                minimal.Right = node.Right;
                node.Right!.Parent = minimal;
            }

            Transplant(node, minimal);
            BalanceUp(parent);
            minimal.Left = node.Left;
            node.Left!.Parent = minimal;
            BalanceUp(minimal);
            OnNodeRemoved(parent, minimal);
        }
    }

    private int GetHeight(AvlNode<TKey, TValue>? node) => node?.Height ?? 0;

    private void UpdateHeight(AvlNode<TKey, TValue> node)
    {
        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
    }

    private int GetBalanceFactor(AvlNode<TKey, TValue> node)
        => GetHeight(node.Left) - GetHeight(node.Right);

    private void RotateLeftAndUpdate(AvlNode<TKey, TValue> x)
    {
        if (x.Right == null) return;
        
        RotateLeft(x);
        UpdateHeight(x);
        
        if (x.Parent != null)
            UpdateHeight(x.Parent);
    }

    private void RotateRightAndUpdate(AvlNode<TKey, TValue> y)
    {
        if (y.Left == null) return;
        
        RotateRight(y);
        UpdateHeight(y);
        
        if (y.Parent != null)
            UpdateHeight(y.Parent);
    }

    private void Balance(AvlNode<TKey, TValue> node)
    {
        if (node == null) return;

        int bf = GetBalanceFactor(node);
        
        if (bf > 1)
        {
            if (GetBalanceFactor(node.Left!) >= 0)
                RotateRightAndUpdate(node);
            else
            {
                RotateLeftAndUpdate(node.Left!);
                RotateRightAndUpdate(node);
            }
        }
        else if (bf < -1)
        {
            if (GetBalanceFactor(node.Right!) <= 0)
                RotateLeftAndUpdate(node);
            else
            {
                RotateRightAndUpdate(node.Right!);
                RotateLeftAndUpdate(node);
            }
        }
        else
        {
            UpdateHeight(node);
        }
    }

    private void BalanceUp(AvlNode<TKey, TValue>? startNode)
    {
        var current = startNode;
        while (current != null)
        {
            Balance(current);
            current = current.Parent;
        }
    }
}