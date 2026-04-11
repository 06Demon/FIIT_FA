using System.Diagnostics.CodeAnalysis;
using TreeDataStructures.Implementations.BST;

namespace TreeDataStructures.Implementations.Splay;

public class SplayTree<TKey, TValue> : BinarySearchTree<TKey, TValue>
{
    protected override BstNode<TKey, TValue> CreateNode(TKey key, TValue value)
        => new(key, value);
    
    protected override void OnNodeAdded(BstNode<TKey, TValue> newNode)
    {
        Splay(newNode);
    }

    public override bool Remove(TKey key)
    {
        var node = FindNode(key);
        if (node == null) return false;
        Splay(node);
        var left = node.Left;
        var right = node.Right;
        if (left != null) left.Parent = null;
        if (right != null) right.Parent = null;
        if (left == null) Root = right;
        else if (right == null) Root = left;
        else
        {
            var max = left;
            while (max.Right != null) max = max.Right;
            Splay(max);
            max.Right = right;
            right.Parent = max;
            Root = max;
        }
        Count--;
        return true;
    }

    public override bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        var node = FindNode(key);
        if (node != null)
        {
            value = node.Value;
            Splay(node);
            return true;
        }
        value = default;
        return false;
    }

    public override bool ContainsKey(TKey key)
    {
        var node = FindNode(key);
        if (node != null)
        {
            Splay(node);
            return true;
        }

        return false;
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
    }
}