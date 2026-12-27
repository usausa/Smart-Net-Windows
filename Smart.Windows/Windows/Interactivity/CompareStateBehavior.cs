namespace Smart.Windows.Interactivity;

using System.Windows;

using Microsoft.Xaml.Behaviors;

using Smart.Windows.Expressions;

public sealed class CompareStateBehavior : Behavior<FrameworkElement>
{
    public static readonly DependencyProperty TargetObjectProperty = DependencyProperty.Register(
        nameof(TargetObject),
        typeof(FrameworkElement),
        typeof(CompareStateBehavior),
        new PropertyMetadata(HandlePropertyChanged));

    public static readonly DependencyProperty BindingProperty = DependencyProperty.Register(
        nameof(Binding),
        typeof(object),
        typeof(CompareStateBehavior),
        new PropertyMetadata(HandlePropertyChanged));

    public static readonly DependencyProperty ParameterProperty = DependencyProperty.Register(
        nameof(Parameter),
        typeof(object),
        typeof(CompareStateBehavior),
        new PropertyMetadata(HandlePropertyChanged));

    public static readonly DependencyProperty ExpressionProperty = DependencyProperty.Register(
        nameof(Expression),
        typeof(ICompareExpression),
        typeof(CompareStateBehavior),
        new PropertyMetadata(CompareExpressions.Equal, HandlePropertyChanged));

    public static readonly DependencyProperty TrueStateProperty = DependencyProperty.Register(
        nameof(TrueState),
        typeof(string),
        typeof(CompareStateBehavior),
        new PropertyMetadata(string.Empty, HandlePropertyChanged));

    public static readonly DependencyProperty FalseStateProperty = DependencyProperty.Register(
        nameof(FalseState),
        typeof(string),
        typeof(CompareStateBehavior),
        new PropertyMetadata(string.Empty, HandlePropertyChanged));

    public FrameworkElement? TargetObject
    {
        get => (FrameworkElement)GetValue(TargetObjectProperty);
        set => SetValue(TargetObjectProperty, value);
    }

    public object? Binding
    {
        get => GetValue(BindingProperty);
        set => SetValue(BindingProperty, value);
    }

    public object? Parameter
    {
        get => GetValue(ParameterProperty);
        set => SetValue(ParameterProperty, value);
    }

    public ICompareExpression? Expression
    {
        get => (ICompareExpression)GetValue(ExpressionProperty);
        set => SetValue(ExpressionProperty, value);
    }

    public string TrueState
    {
        get => (string)GetValue(TrueStateProperty);
        set => SetValue(TrueStateProperty, value);
    }

    public string FalseState
    {
        get => (string)GetValue(FalseStateProperty);
        set => SetValue(FalseStateProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();

        AssociatedObject.Loaded += OnLoaded;
        if (AssociatedObject.IsLoaded)
        {
            UpdateState(false);
        }
    }

    protected override void OnDetaching()
    {
        AssociatedObject.Loaded -= OnLoaded;

        base.OnDetaching();
    }

    private void OnLoaded(object sender, RoutedEventArgs e) => UpdateState(false);

    private static void HandlePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue)
        {
            return;
        }

        ((CompareStateBehavior)d).UpdateState(true);
    }

    private void UpdateState(bool useTransitions)
    {
        if (AssociatedObject is null)
        {
            return;
        }

        var expression = Expression ?? CompareExpressions.Equal;
        var stateName = expression.Eval(Binding, Parameter) ? TrueState : FalseState;
        VisualStateUtilities.GoToState(TargetObject ?? AssociatedObject, stateName, useTransitions);
    }
}
