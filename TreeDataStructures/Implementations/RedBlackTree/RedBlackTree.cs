using TreeDataStructures.Core;

namespace TreeDataStructures.Implementations.RedBlackTree;

public class RedBlackTree<TKey, TValue> : BinarySearchTreeBase<TKey, TValue, RbNode<TKey, TValue>>
{
    protected override RbNode<TKey, TValue> CreateNode(TKey key, TValue value)
        => new RbNode<TKey, TValue>(key, value);

    protected override void OnNodeAdded(RbNode<TKey, TValue> newNode)
    {
        FixInsert(newNode);
    }

    protected override void RemoveNode(RbNode<TKey, TValue> node)
    {
        var originalColor = node.Color;
        RbNode<TKey, TValue>? x = null;
        RbNode<TKey, TValue>? parent = null;
        bool xIsLeft = false;

        if (node.Left == null)
        {
            x = node.Right;
            parent = node.Parent;
            if (parent != null)
                xIsLeft = (parent.Left == node);
            Transplant(node, node.Right);
        }
        else if (node.Right == null)
        {
            x = node.Left;
            parent = node.Parent;
            if (parent != null)
                xIsLeft = (parent.Left == node);
            Transplant(node, node.Left);
        }
        else
        {
            var successor = node.Right;
            while (successor.Left != null)
                successor = successor.Left;

            originalColor = successor.Color;
            x = successor.Right;
            parent = successor.Parent;
            if (x != null)
                xIsLeft = (x == parent?.Left);
            else if (parent != null)
                xIsLeft = (parent.Left == successor);

            if (successor.Parent != node)
            {
                Transplant(successor, successor.Right);
                successor.Right = node.Right;
                node.Right!.Parent = successor;
                parent = successor.Parent;
                if (x != null)
                    xIsLeft = (x == parent?.Left);
                else if (parent != null)
                    xIsLeft = (parent.Left == successor);
            }
            else
            {
                parent = successor;
                if (x != null)
                    xIsLeft = (x == successor.Right);
                else
                    xIsLeft = false;
            }

            Transplant(node, successor);
            successor.Left = node.Left;
            node.Left!.Parent = successor;
            SetColor(successor, node.Color);
        }

        if (originalColor == RbColor.Black)
            FixDelete(x, parent, xIsLeft);

        if (Root != null)
            Root.Color = RbColor.Black;
    }

    private static RbColor GetColor(RbNode<TKey, TValue>? node)
        => node?.Color ?? RbColor.Black;

    private static void SetColor(RbNode<TKey, TValue>? node, RbColor color)
    {
        if (node != null)
            node.Color = color;
    }

    private static bool IsRed(RbNode<TKey, TValue>? node)
        => node != null && node.Color == RbColor.Red;

    private static bool IsBlack(RbNode<TKey, TValue>? node)
        => node == null || node.Color == RbColor.Black;

    private void FixInsert(RbNode<TKey, TValue> node)
    {
        while (node != Root && IsRed(node.Parent))
        {
            var parent = node.Parent!;
            var grand = parent.Parent!;

            if (parent == grand.Left)
            {
                var uncle = grand.Right;
                if (IsRed(uncle))
                {
                    SetColor(parent, RbColor.Black);
                    SetColor(uncle, RbColor.Black);
                    SetColor(grand, RbColor.Red);
                    node = grand;
                }
                else
                {
                    if (node == parent.Right)
                    {
                        node = parent;
                        RotateLeft(node);
                        parent = node.Parent!;
                        grand = parent.Parent!;
                    }
                    SetColor(parent, RbColor.Black);
                    SetColor(grand, RbColor.Red);
                    RotateRight(grand);
                }
            }
            else
            {
                var uncle = grand.Left;
                if (IsRed(uncle))
                {
                    SetColor(parent, RbColor.Black);
                    SetColor(uncle, RbColor.Black);
                    SetColor(grand, RbColor.Red);
                    node = grand;
                }
                else
                {
                    if (node == parent.Left)
                    {
                        node = parent;
                        RotateRight(node);
                        parent = node.Parent!;
                        grand = parent.Parent!;
                    }
                    SetColor(parent, RbColor.Black);
                    SetColor(grand, RbColor.Red);
                    RotateLeft(grand);
                }
            }
        }
        if (Root != null)
            Root.Color = RbColor.Black;
    }

    private void FixDelete(RbNode<TKey, TValue>? node, RbNode<TKey, TValue>? parent, bool nodeIsLeft)
    {
        while (node != Root && IsBlack(node))
        {
            if (node != null)
                parent = node.Parent;
            if (parent == null)
                break;

            RbNode<TKey, TValue>? sibling;
            if (nodeIsLeft)
            {
                sibling = parent.Right;
                if (IsRed(sibling))
                {
                    SetColor(sibling, RbColor.Black);
                    SetColor(parent, RbColor.Red);
                    RotateLeft(parent);
                    sibling = parent.Right;
                }
                if (IsBlack(sibling?.Left) && IsBlack(sibling?.Right))
                {
                    SetColor(sibling, RbColor.Red);
                    node = parent;
                    nodeIsLeft = (parent.Parent != null && parent.IsLeftChild);
                    continue;
                }
                else
                {
                    if (IsBlack(sibling?.Right))
                    {
                        SetColor(sibling?.Left, RbColor.Black);
                        SetColor(sibling, RbColor.Red);
                        RotateRight(sibling!);
                        sibling = parent.Right;
                    }
                    SetColor(sibling, GetColor(parent));
                    SetColor(parent, RbColor.Black);
                    SetColor(sibling?.Right, RbColor.Black);
                    RotateLeft(parent);
                    node = Root;
                    break;
                }
            }
            else
            {
                sibling = parent.Left;
                if (IsRed(sibling))
                {
                    SetColor(sibling, RbColor.Black);
                    SetColor(parent, RbColor.Red);
                    RotateRight(parent);
                    sibling = parent.Left;
                }
                if (IsBlack(sibling?.Left) && IsBlack(sibling?.Right))
                {
                    SetColor(sibling, RbColor.Red);
                    node = parent;
                    nodeIsLeft = (parent.Parent != null && parent.IsLeftChild);
                    continue;
                }
                else
                {
                    if (IsBlack(sibling?.Left))
                    {
                        SetColor(sibling?.Right, RbColor.Black);
                        SetColor(sibling, RbColor.Red);
                        RotateLeft(sibling!);
                        sibling = parent.Left;
                    }
                    SetColor(sibling, GetColor(parent));
                    SetColor(parent, RbColor.Black);
                    SetColor(sibling?.Left, RbColor.Black);
                    RotateRight(parent);
                    node = Root;
                    break;
                }
            }
            if (node != null)
                nodeIsLeft = (node.Parent != null && node.IsLeftChild);
        }

        if (node != null)
            SetColor(node, RbColor.Black);
        else if (Root != null)
            Root.Color = RbColor.Black;
    }
}