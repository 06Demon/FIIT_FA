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

    protected override void OnNodeRemoved(BstNode<TKey, TValue>? parent, BstNode<TKey, TValue>? child)
    {
        var splaying = parent ?? child;
        if (splaying != null)
        {
            Splay(splaying);
        }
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