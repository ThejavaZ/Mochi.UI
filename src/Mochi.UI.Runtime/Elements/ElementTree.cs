using Mochi.UI.Core;

namespace Mochi.UI.Runtime;


public sealed class ElementTree
{
    public Element? Root { get; private set; }

    /// <summary>
    /// Raised when state inside a nested component (via <see cref="ComponentView"/>)
    /// changes and the tree must be re-rendered.
    /// </summary>
    public event Action? SubtreeInvalidated;

    public void Mount(Widget widget)
    {
        if (Root is not null)
        {
            throw new InvalidOperationException("The element tree is already mounted.");
        }

        Root = CreateElement(widget, null);
    }

    public void Update(Widget widget)
    {
        Root = Reconcile(Root, widget, null);
    }

    public void Unmount()
    {
        Root?.Unmount();
        Root = null;
    }

    private Element Reconcile(Element? current, Widget next, Element? parent)
    {
        if (current is null || current.Widget.GetType() != next.GetType())
        {
            current?.Unmount();
            return CreateElement(next, parent);
        }

        current.Update(next);
        ReconcileChildren(current, next.GetChildren());
        return current;
    }

    private void ReconcileChildren(Element parent, IReadOnlyList<Widget> widgets)
    {
        var existing = parent.Children.ToArray();
        var used = new HashSet<Element>();
        var next = new List<Element>(widgets.Count);
        var keys = new HashSet<string>();

        for (var index = 0; index < widgets.Count; index++)
        {
            var widget = widgets[index];
            var key = widget.Key;

            if (key is not null && !keys.Add(key))
            {
                throw new InvalidOperationException(
                    $"Duplicate key '{key}' found among sibling widgets.");
            }

            var candidate = FindCandidate(existing, used, index, key);
            var element = Reconcile(candidate, widget, parent);
            used.Add(element);
            next.Add(element);
        }

        foreach (var oldElement in existing)
        {
            if (!used.Contains(oldElement))
            {
                oldElement.Unmount();
            }
        }

        parent.Children.Clear();
        foreach (var element in next)
        {
            parent.Children.Add(element);
        }
    }

    private static Element? FindCandidate(
        Element[] existing,
        ISet<Element> used,
        int index,
        string? key)
    {
        if (key is not null)
        {
            return existing.FirstOrDefault(
                element => !used.Contains(element) && element.Widget.Key == key);
        }

        if (index < existing.Length &&
            !used.Contains(existing[index]) &&
            existing[index].Widget.Key is null)
        {
            return existing[index];
        }

        return null;
    }

    private Element CreateElement(Widget widget, Element? parent)
    {
        var element = new MountedElement(this);
        element.Mount(widget, parent);
        element.AttachIfComponentView();

        foreach (var child in widget.GetChildren())
        {
            element.Children.Add(CreateElement(child, element));
        }

        return element;
    }

    private sealed class MountedElement(ElementTree tree) : Element
    {
        private ComponentView? _attachedView;
        private Action? _invalidatedHandler;

        /// <summary>
        /// Mounts the nested component and subscribes to its invalidation so
        /// child state changes trigger a re-render of the tree.
        /// </summary>
        public void AttachIfComponentView()
        {
            if (Widget is not ComponentView view)
            {
                return;
            }

            _attachedView = view;
            view.Component.Mount();

            _invalidatedHandler = () =>
            {
                if (IsMounted)
                {
                    tree.SubtreeInvalidated?.Invoke();
                }
            };
            view.Component.Invalidated += _invalidatedHandler;
        }

        public override void Update(Widget widget)
        {
            var previous = Widget as ComponentView;

            base.Update(widget);

            if (Widget is not ComponentView next)
            {
                // The view was replaced by a regular widget
                DetachComponentView();
                return;
            }

            if (previous is null)
            {
                AttachIfComponentView();
                return;
            }

            if (!ReferenceEquals(previous.Component, next.Component))
            {
                // The parent swapped the hosted component (e.g. navigation)
                DetachComponentView();
                AttachIfComponentView();
            }
        }

        public override void Unmount()
        {
            DetachComponentView();
            base.Unmount();
        }

        private void DetachComponentView()
        {
            if (_attachedView is null || _invalidatedHandler is null)
            {
                return;
            }

            _attachedView.Component.Invalidated -= _invalidatedHandler;
            _attachedView.Component.Unmount();
            _attachedView = null;
            _invalidatedHandler = null;
        }
    }
}
