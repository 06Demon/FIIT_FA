using System.Diagnostics.CodeAnalysis;
using TreeDataStructures.Implementations.BST;

namespace TreeDataStructures.Implementations.Splay;

public class SplayTree<TKey, TValue> : BinarySearchTree<TKey, TValue>
    where TKey : IComparable<TKey>
{
    protected override BstNode<TKey, TValue> CreateNode(TKey key, TValue value)
        => new(key, value);
    
    protected override void OnNodeAdded(BstNode<TKey, TValue> newNode)
    {
    }

    protected override void OnNodeRemoved(BstNode<TKey, TValue>? parent, BstNode<TKey, TValue>? child)
    {
    }
    
    public override bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        var node = SplayFind(key);
        if (node != null)
        {
            value = node.Value;
            return true;
        }
        value = default;
        return false;
    }

    public override bool ContainsKey(TKey key)
        => SplayFind(key) != null;

    public override void Add(TKey key, TValue value)
    {
        if (Root == null)
        {
            Root = CreateNode(key, value);
            Count++;
            return;
        }

        BstNode<TKey, TValue> current = Root!;
        BstNode<TKey, TValue>? parent = null;
        int cmp = 0;

        while (current != null)
        {
            parent = current;
            cmp = Comparer.Compare(key, current.Key);
            if (cmp == 0)
            {
                current.Value = value;
                Splay(current);
                return;
            }
            current = cmp < 0 ? current.Left : current.Right;
        }

        BstNode<TKey, TValue> newNode = CreateNode(key, value);
        if (cmp < 0)
            parent!.Left = newNode;
        else
            parent!.Right = newNode;

        newNode.Parent = parent;
        Count++;
        Splay(newNode);
    }

    public override bool Remove(TKey key)
    {
        var node = SplayFind(key);
        if (node == null)
            return false;

        var left = Root!.Left;
        var right = Root!.Right;

        if (left != null) left.Parent = null;
        if (right != null) right.Parent = null;

        Root = null;

        if (left == null)
        {
            Root = right;
        }
        else if (right == null)
        {
            Root = left;
        }
        else
        {
            var max = left;
            while (max.Right != null)
                max = max.Right;

            Splay(max);
            max.Right = right;
            right.Parent = max;
            Root = max;
        }

        Count--;
        return true;
    }

    private BstNode<TKey, TValue>? SplayFind(TKey key)
    {
        BstNode<TKey, TValue>? current = Root;
        BstNode<TKey, TValue>? last = null;

        while (current != null)
        {
            last = current;
            int cmp = Comparer.Compare(key, current.Key);
            if (cmp == 0)
            {
                Splay(current);
                return current;
            }
            current = cmp < 0 ? current.Left : current.Right;
        }

        if (last != null)
            Splay(last);
        return null;
    }

    private void Splay(BstNode<TKey, TValue> node)
    {
        if (node == null) return;

        while (node.Parent != null)
        {
            var parent = node.Parent;
            var grandparent = parent.Parent;

            if (grandparent == null)
            {
                if (node == parent.Left)
                    RotateRight(parent);
                else
                    RotateLeft(parent);
            }
            else
            {
                if (node == parent.Left && parent == grandparent.Left)
                {
                    RotateRight(grandparent);
                    RotateRight(parent);
                }
                else if (node == parent.Right && parent == grandparent.Right)
                {
                    RotateLeft(grandparent);
                    RotateLeft(parent);
                }
                else if (node == parent.Left && parent == grandparent.Right)
                {
                    RotateRight(parent);
                    RotateLeft(grandparent);
                }
                else // node == parent.Right && parent == grandparent.Left
                {
                    RotateLeft(parent);
                    RotateRight(grandparent);
                }
            }
        }

        Root = node;
    }
}