using Avalonia;
using AControls = global::Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using APrimitives = global::Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Layout;
using Mochi.UI.Runtime;
using Avalonia.Threading;
using MochiButton = Mochi.UI.Controls.Button;
using AFontWeight = global::Avalonia.Media.FontWeight;
using AFontStyle = global::Avalonia.Media.FontStyle;
using ATextTrimming = global::Avalonia.Media.TextTrimming;
using MFontWeight = Mochi.UI.Controls.FontWeight;
using MFontSlant = Mochi.UI.Controls.FontSlant;
using MTextOverflow = Mochi.UI.Controls.TextOverflow;

namespace Mochi.UI.Hosting.Avalonia;

internal sealed class AvaloniaRenderer
{
    private readonly ThemeData _theme;
    private readonly Dictionary<Element, AControls.Control> _controls = [];
    private readonly Dictionary<Element, bool> _passwordVisibility = [];
    private int _updateDepth;
    private double _viewportWidth = 480;
    public readonly Mochi.UI.Core.FocusManager FocusManager = new();

    public AvaloniaRenderer(ThemeData theme) => _theme = theme;

    public ThemeData Theme => _theme;

    public AControls.Control Render(Element element)
    {
        if (!_controls.TryGetValue(element, out var control) ||
            HasWrapper(control) != NeedsWrapper(element.Widget))
        {
            control = Create(element);
            _controls[element] = control;
        }

        Update(element, control);
        return control;
    }

    public AControls.Control Render(Element element, Mochi.UI.Core.Size viewport)
    {
        _viewportWidth = viewport.Width;
        var control = Render(element);
        var layout = LayoutEngine.Layout(
            element.Widget,
            new Constraints(0, viewport.Width, 0, viewport.Height));
        ApplyLayout(element, layout, control);
        return control;
    }

    private AControls.Control Create(Element element)
    {
        AControls.Control native = element.Widget switch
        {
            Text => new AControls.TextBlock(),
            AnimatedContent => CreateAnimatedContent(element),
            AnimatedWidget => CreateAnimatedWidget(element),
            ErrorBoundary => CreateErrorBoundary(element),
            StatCard => CreateStatCard(element),
            Icon icon => new AControls.TextBlock
            {
                Text = Glyph(icon.Kind),
                FontSize = icon.Size,
                HorizontalAlignment = HorizontalAlignment.Center
            },
            IconButton iconButton => new AControls.Button
            {
                Content = Glyph(iconButton.Kind),
                Width = iconButton.Size,
                Height = iconButton.Size,
                FontSize = iconButton.Size * 0.55
            }.Also(button => button.Click += (_, _) => iconButton.OnClick()),
            Column or Row or Box or Stack or ComponentView => new AControls.Canvas(),
            Spacer => new AControls.Border(),
            TextField => new AControls.TextBox
            {
                MinWidth = 240,
                Height = 44,
                Padding = new Thickness(14, 10),
                CornerRadius = new CornerRadius(8),
                HorizontalAlignment = HorizontalAlignment.Center,
                Background = Brush(new UiColor(30, 33, 40)),
                Foreground = Brush(_theme.Text),
                BorderBrush = Brush(_theme.Border),
                BorderThickness = new Thickness(1),
                SelectionBrush = Brush(_theme.Primary),
                Focusable = true,
                IsTabStop = true,
                IsEnabled = true,
                IsHitTestVisible = true
            }.Also(textBox =>
                {
                    textBox.PointerPressed += (_, _) =>
                        textBox.Focus(NavigationMethod.Pointer);
                    textBox.PointerReleased += (_, _) =>
                        textBox.Focus(NavigationMethod.Pointer);
                    textBox.TextChanged += (_, _) =>
                    {
                        if (_updateDepth > 0)
                        {
                            return;
                        }

                        if (element.Widget is TextField currentTextField)
                        {
                            currentTextField.OnChanged?.Invoke(textBox.Text ?? string.Empty);
                        }
                    };
                }),
            PasswordField => CreatePasswordField(element),
            Select => new AControls.ComboBox
            {
                MinWidth = 240
            }.Also(comboBox =>
                comboBox.PropertyChanged += (_, args) =>
                {
                    if (_updateDepth > 0)
                    {
                        return;
                    }

                    if (args.Property.Name == "SelectedIndex" &&
                        element.Widget is Select currentSelect)
                    {
                        currentSelect.OnChanged?.Invoke(comboBox.SelectedIndex);
                    }
                }),
            DatePicker => new AControls.DatePicker
            {
                MinWidth = 240
            }.Also(datePicker =>
                datePicker.PropertyChanged += (_, args) =>
                {
                    if (_updateDepth > 0)
                    {
                        return;
                    }

                    if (args.Property.Name == "SelectedDate" &&
                        element.Widget is DatePicker currentDatePicker)
                    {
                        currentDatePicker.OnChanged?.Invoke(datePicker.SelectedDate?.DateTime);
                    }
                }),
            TimePicker => new AControls.TimePicker
            {
                MinWidth = 240
            }.Also(timePicker =>
                timePicker.PropertyChanged += (_, args) =>
                {
                    if (_updateDepth > 0)
                    {
                        return;
                    }

                    if (args.Property.Name == "SelectedTime" &&
                        element.Widget is TimePicker currentTimePicker)
                    {
                        currentTimePicker.OnChanged?.Invoke(timePicker.SelectedTime);
                    }
                }),
            Calendar => new AControls.Calendar().Also(calendar =>
                calendar.PropertyChanged += (_, args) =>
                {
                    if (_updateDepth > 0)
                    {
                        return;
                    }

                    if (args.Property.Name == "SelectedDate" &&
                        element.Widget is Calendar currentCalendar)
                    {
                        currentCalendar.OnChanged?.Invoke(calendar.SelectedDate);
                    }
                }),
            Checkbox => new AControls.CheckBox().Also(checkBox =>
                checkBox.PropertyChanged += (_, args) =>
                {
                    if (_updateDepth > 0)
                    {
                        return;
                    }

                    if (args.Property.Name == "IsChecked" &&
                        element.Widget is Checkbox currentCheckbox)
                    {
                        currentCheckbox.OnChanged?.Invoke(checkBox.IsChecked == true);
                    }
                }),
            Switch => new APrimitives.ToggleButton().Also(toggleSwitch =>
                toggleSwitch.PropertyChanged += (_, args) =>
                {
                    if (_updateDepth > 0)
                    {
                        return;
                    }

                    if (args.Property.Name == "IsChecked" &&
                        element.Widget is Switch currentSwitch)
                    {
                        currentSwitch.OnChanged?.Invoke(toggleSwitch.IsChecked == true);
                    }
                }),
            RadioButton => new AControls.RadioButton().Also(radioButton =>
                radioButton.PropertyChanged += (_, args) =>
                {
                    if (_updateDepth > 0)
                    {
                        return;
                    }

                    if (args.Property.Name == "IsChecked" &&
                        element.Widget is RadioButton currentRadioButton)
                    {
                        currentRadioButton.OnChanged?.Invoke(radioButton.IsChecked == true);
                    }
                }),
            Slider => new AControls.Slider().Also(slider =>
                slider.PropertyChanged += (_, args) =>
                {
                    if (_updateDepth > 0)
                    {
                        return;
                    }

                    if (args.Property.Name == "Value" &&
                        element.Widget is Slider currentSlider)
                    {
                        currentSlider.OnChanged?.Invoke(slider.Value);
                    }
                }),
            ProgressBar => new AControls.ProgressBar
            {
                MinWidth = 240
            },
            ProgressRing => new AControls.ProgressBar
            {
                IsIndeterminate = true,
                Width = 32,
                Height = 32
            },
            Divider => new AControls.Border(),
            Card => new AControls.Border
            {
                Padding = new Thickness(20),
                CornerRadius = new CornerRadius(12),
                Background = Brush(_theme.Surface),
                BorderBrush = Brush(_theme.Border),
                BorderThickness = new Thickness(1),
                BoxShadow = BoxShadows.Parse("0 2 8 0 rgba(0,0,0,0.1)"),
                Child = CreatePanel(Orientation.Vertical)
            },
            Image => new AControls.Image
            {
                Stretch = Stretch.Uniform
            },
            ScrollView or ListView => new AControls.ScrollViewer
            {
                VerticalScrollBarVisibility = APrimitives.ScrollBarVisibility.Auto,
                Content = CreatePanel(Orientation.Vertical)
            },
            Dialog => new AControls.Border
            {
                Padding = new Thickness(20),
                Background = Brush(_theme.Surface),
                BorderBrush = Brush(_theme.Border),
                BorderThickness = new Thickness(1),
                Child = CreatePanel(Orientation.Vertical)
            },
            Alert => new AControls.Border
            {
                Padding = new Thickness(12),
                Background = Brushes.LightYellow,
                Child = new AControls.TextBlock()
            },
            Snackbar => new AControls.Border
            {
                Padding = new Thickness(12),
                Background = Brushes.DimGray,
                Child = new AControls.TextBlock
                {
                    Foreground = Brush(new UiColor(255, 255, 255))
                }
            },
            Tooltip => new AControls.Border
            {
                Padding = new Thickness(8),
                Background = Brush(new UiColor(235, 238, 243)),
                Child = CreatePanel(Orientation.Vertical)
            },
            BottomSheet => new AControls.Border
            {
                Padding = new Thickness(20),
                Background = Brush(_theme.Surface),
                BorderBrush = Brush(_theme.Border),
                BorderThickness = new Thickness(1),
                Child = CreatePanel(Orientation.Vertical)
            },
            AppBar => new AControls.Border
            {
                Height = 56,
                Background = Brush(_theme.Primary),
                BoxShadow = BoxShadows.Parse("0 2 8 0 rgba(0,0,0,0.2)"),
                Child = new AControls.DockPanel
                {
                    LastChildFill = true
                }
            },
            FloatingActionButton => new AControls.Border
            {
                Width = 56,
                Height = 56,
                CornerRadius = new CornerRadius(16),
                BoxShadow = BoxShadows.Parse("0 4 12 0 rgba(0,0,0,0.3)"),
                Child = new AControls.Button
                {
                    Width = 56,
                    Height = 56,
                    Padding = new Thickness(0),
                    CornerRadius = new CornerRadius(16),
                    Background = Brush(_theme.Primary),
                    Foreground = Brushes.White,
                    FontSize = 24,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center
                }.Also(button =>
                    button.Click += (_, _) =>
                    {
                        if (element.Widget is FloatingActionButton currentFab)
                        {
                            currentFab.OnClick();
                        }
                    })
            },
            Scaffold => new AControls.Canvas(),
            NavigationBar => CreateNavigationBar(element, horizontal: true),
            NavigationRail => CreateNavigationBar(element, horizontal: false),
            AdaptiveNavigation => new AControls.StackPanel
            {
                Background = Brush(_theme.Surface),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Bottom
            },
            Drawer => new AControls.Border
            {
                Padding = new Thickness(16),
                MinWidth = 240,
                Background = Brush(_theme.Surface),
                BorderBrush = Brush(_theme.Border),
                BorderThickness = new Thickness(1),
                Child = CreatePanel(Orientation.Vertical)
            },
            MochiButton => new AControls.Button
            {
                Padding = new Thickness(20, 10),
                CornerRadius = new CornerRadius(8),
                FontSize = 14,
                FontWeight = AFontWeight.Medium,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center
            }.Also(button =>
                button.Click += (_, _) =>
                {
                    if (element.Widget is MochiButton currentButton)
                    {
                        currentButton.OnClick();
                    }
                }),
            _ => throw new NotSupportedException(
                $"Widget '{element.Widget.GetType().Name}' is not supported.")
        };

        return ApplyModifier(native, element.Widget.Layout);
    }

    private void Update(Element element, AControls.Control root)
    {
        _updateDepth++;
        try
        {
            UpdateCore(element, root);
        }
        finally
        {
            _updateDepth--;
        }
    }

    private void UpdateCore(Element element, AControls.Control root)
    {
        if (element.Widget is ErrorBoundary errorBoundary &&
            root is AControls.Border errorBoundaryBorder)
        {
            UpdateErrorBoundary(errorBoundary, element, errorBoundaryBorder);
            UpdateModifier(root, element.Widget.Layout);
            return;
        }

        if (element.Widget is AnimatedWidget animatedWidget &&
            root is AControls.Border animatedWidgetBorder)
        {
            UpdateAnimatedWidget(animatedWidget, element, animatedWidgetBorder);
            UpdateModifier(root, element.Widget.Layout);
            return;
        }

        if (element.Widget is AnimatedContent animated &&
            root is AControls.Border animatedBorder)
        {
            UpdateAnimatedContent(animated, element, animatedBorder);
            UpdateModifier(root, element.Widget.Layout);
            return;
        }

        var native = GetNativeControl(root);

        switch (element.Widget)
        {
            case Text text when native is AControls.TextBlock textBlock:
                textBlock.Text = text.Value;
                textBlock.FontSize = text.FontSize;
                textBlock.FontWeight = text.Weight switch
                {
                    MFontWeight.Bold => AFontWeight.Bold,
                    MFontWeight.Light => AFontWeight.Light,
                    MFontWeight.Medium => AFontWeight.Medium,
                    MFontWeight.SemiBold => AFontWeight.SemiBold,
                    MFontWeight.ExtraBold => AFontWeight.ExtraBold,
                    _ => AFontWeight.Normal
                };
                textBlock.FontStyle = text.Slant switch
                {
                    MFontSlant.Italic => AFontStyle.Italic,
                    MFontSlant.Oblique => AFontStyle.Oblique,
                    _ => AFontStyle.Normal
                };
                if (text.TextColor is { } color)
                {
                    textBlock.Foreground = new SolidColorBrush(
                        Color.FromArgb(color.Alpha, color.Red, color.Green, color.Blue));
                }
                textBlock.TextTrimming = text.Overflow switch
                {
                    MTextOverflow.Ellipsis => ATextTrimming.CharacterEllipsis,
                    _ => ATextTrimming.None
                };
                if (text.MaxLines is { } maxLines)
                {
                    textBlock.MaxLines = maxLines;
                }
                break;
            case Column:
            case Row:
            case Box:
            case Stack:
            case ComponentView:
                if (native is AControls.Panel panel)
                {
                    UpdateChildren(panel, element);
                }

                break;
            case Spacer spacer when native is AControls.Border spacerBorder:
                spacerBorder.Width = spacer.Width > 0 ? spacer.Width : double.NaN;
                spacerBorder.Height = spacer.Height > 0 ? spacer.Height : double.NaN;
                break;
            case TextField textField when native is AControls.TextBox textBox:
                if (textBox.Text != textField.Value)
                {
                    textBox.Text = textField.Value;
                }

                textBox.PlaceholderText = textField.Placeholder;
                textBox.PasswordChar = textField.IsPassword ? '•' : '\0';
                break;
            case PasswordField passwordField when native is AControls.Grid passwordGrid:
                UpdatePasswordField(passwordGrid, element, passwordField);
                break;
            case PasswordField passwordField when native is AControls.TextBox passwordBox:
                if (passwordBox.Text != passwordField.Value)
                {
                    passwordBox.Text = passwordField.Value;
                }

                passwordBox.PlaceholderText = passwordField.Placeholder;
                passwordBox.PasswordChar = '•';
                break;
            case Select select when native is AControls.ComboBox comboBox:
                comboBox.ItemsSource = select.Options;
                if (comboBox.SelectedIndex != select.SelectedIndex)
                {
                    comboBox.SelectedIndex = select.SelectedIndex;
                }

                break;
            case DatePicker datePicker when native is AControls.DatePicker avaloniaDatePicker:
                if (avaloniaDatePicker.SelectedDate != datePicker.SelectedDate)
                {
                    avaloniaDatePicker.SelectedDate = datePicker.SelectedDate;
                }

                break;
            case TimePicker timePicker when native is AControls.TimePicker avaloniaTimePicker:
                if (avaloniaTimePicker.SelectedTime != timePicker.SelectedTime)
                {
                    avaloniaTimePicker.SelectedTime = timePicker.SelectedTime;
                }

                break;
            case Calendar calendar when native is AControls.Calendar avaloniaCalendar:
                if (avaloniaCalendar.SelectedDate != calendar.SelectedDate)
                {
                    avaloniaCalendar.SelectedDate = calendar.SelectedDate;
                }

                break;
            case Checkbox checkbox when native is AControls.CheckBox checkBox:
                checkBox.Content = checkbox.Label;
                if (checkBox.IsChecked != checkbox.IsChecked)
                {
                    checkBox.IsChecked = checkbox.IsChecked;
                }

                break;
            case Switch @switch when native is APrimitives.ToggleButton toggleSwitch:
                toggleSwitch.Content = @switch.Label;
                if (toggleSwitch.IsChecked != @switch.IsOn)
                {
                    toggleSwitch.IsChecked = @switch.IsOn;
                }

                break;
            case RadioButton radioButton when native is AControls.RadioButton radio:
                radio.Content = radioButton.Label;
                radio.GroupName = radioButton.Group;
                if (radio.IsChecked != radioButton.IsSelected)
                {
                    radio.IsChecked = radioButton.IsSelected;
                }

                break;
            case Slider slider when native is AControls.Slider avaloniaSlider:
                avaloniaSlider.Minimum = slider.Minimum;
                avaloniaSlider.Maximum = slider.Maximum;
                if (!double.Equals(avaloniaSlider.Value, slider.Value))
                {
                    avaloniaSlider.Value = slider.Value;
                }

                break;
            case ProgressBar progressBar when native is AControls.ProgressBar avaloniaProgressBar:
                avaloniaProgressBar.Maximum = progressBar.Maximum;
                avaloniaProgressBar.IsIndeterminate = progressBar.IsIndeterminate;
                if (!progressBar.IsIndeterminate &&
                    !double.Equals(avaloniaProgressBar.Value, progressBar.Value))
                {
                    avaloniaProgressBar.Value = progressBar.Value;
                }

                break;
            case ProgressRing ring when native is AControls.ProgressBar progressRing:
                progressRing.IsIndeterminate = ring.IsActive;
                progressRing.Width = ring.Size;
                progressRing.Height = ring.Size;
                break;
            case Divider divider when native is AControls.Border dividerBorder:
                dividerBorder.Height = divider.Thickness;
                dividerBorder.Background = Brush(_theme.Border);
                break;
            case Card:
                if (native is AControls.Panel cardPanel)
                {
                    UpdateCardChildren(cardPanel, element);
                }

                break;
            case Image image when native is AControls.Image avaloniaImage:
                avaloniaImage.Width = image.Width > 0 ? image.Width : double.NaN;
                avaloniaImage.Height = image.Height > 0 ? image.Height : double.NaN;
                avaloniaImage.Source = LoadBitmap(image.Source);
                break;
            case ScrollView:
            case ListView:
                if (native is AControls.ScrollViewer scrollViewer &&
                    scrollViewer.Content is AControls.Panel scrollPanel)
                {
                    UpdateChildren(scrollPanel, element);
                }

                break;
            case Dialog dialog when native is AControls.Panel dialogPanel:
                root.IsVisible = dialog.IsOpen;
                UpdateDialog(dialogPanel, dialog, element);
                break;
            case Alert alert when native is AControls.TextBlock alertText:
                alertText.Text = $"[{alert.Severity}] {alert.Message}";
                break;
            case Snackbar snackbar when native is AControls.TextBlock snackbarText:
                root.IsVisible = snackbar.IsVisible;
                snackbarText.Text = snackbar.Message;
                break;
            case Tooltip tooltip when native is AControls.Panel tooltipPanel:
                UpdateTooltip(tooltipPanel, tooltip, element);
                break;
            case BottomSheet sheet when native is AControls.Panel sheetPanel:
                root.IsVisible = sheet.IsOpen;
                UpdateCardChildren(sheetPanel, element);
                break;
            case AppBar appBar when native is AControls.DockPanel dockPanel:
                UpdateAppBar(appBar, element, dockPanel);
                break;
            case FloatingActionButton fab when native is AControls.Button fabButton:
                fabButton.Content = Glyph(fab.Icon);
                fabButton.Background = Brush(_theme.Primary);
                fabButton.Foreground = Brushes.White;
                break;
            case Scaffold when native is AControls.Panel scaffoldPanel:
                UpdateScaffoldChildren(scaffoldPanel, element);
                break;
            case NavigationBar navigationBar when native is AControls.Panel navigationPanel:
                UpdateNavigationBar(navigationPanel, navigationBar, horizontal: true);
                break;
            case NavigationRail navigationRail when native is AControls.Panel navigationPanel:
                UpdateNavigationBar(navigationPanel, navigationRail, horizontal: false);
                break;
            case AdaptiveNavigation adaptive when native is AControls.StackPanel adaptivePanel:
                UpdateAdaptiveNavigation(adaptivePanel, adaptive);
                break;
            case Drawer drawer when native is AControls.Panel drawerPanel:
                root.IsVisible = drawer.IsOpen;
                UpdateDrawer(drawerPanel, element);
                break;
            case StatCard stat when native is AControls.Border statBorder:
                if (statBorder.Child is AControls.StackPanel statPanel)
                {
                    if (statPanel.Children.Count >= 3)
                    {
                        if (statPanel.Children[0] is AControls.TextBlock label)
                            label.Text = stat.Label;
                        if (statPanel.Children[1] is AControls.TextBlock value)
                            value.Text = stat.Value;
                        if (statPanel.Children[2] is AControls.TextBlock change)
                        {
                            change.Text = stat.Change;
                            change.Foreground = stat.Change.StartsWith('+')
                                ? new SolidColorBrush(Color.FromArgb(100, 255, 150, 100))
                                : new SolidColorBrush(Color.FromArgb(255, 255, 100, 100));
                        }
                    }
                }
                break;
            case MochiButton button when native is AControls.Button avaloniaButton:
                avaloniaButton.Content = button.IsLoading ? "..." : button.Label;
                avaloniaButton.IsEnabled = button.IsEnabled;
                avaloniaButton.FontSize = 14;
                avaloniaButton.FontWeight = AFontWeight.Medium;
                avaloniaButton.Padding = new Thickness(20, 10);
                avaloniaButton.CornerRadius = new CornerRadius(8);
                avaloniaButton.HorizontalContentAlignment = HorizontalAlignment.Center;
                avaloniaButton.VerticalContentAlignment = VerticalAlignment.Center;
                ApplyButtonVariant(avaloniaButton, button.Variant, button.IsEnabled);
                break;
        }

        UpdateModifier(root, element.Widget.Layout);
    }

    private void UpdateChildren(AControls.Panel panel, Element element)
    {
        var desired = new AControls.Control[element.Children.Count];
        for (var index = 0; index < element.Children.Count; index++)
        {
            desired[index] = Render(element.Children[index]);
        }

        SyncChildren(panel, desired, offset: 0);
    }

    /// <summary>
    /// Syncs <paramref name="desired"/> controls into the panel at
    /// <paramref name="offset"/>, reusing cached controls. Detaches controls
    /// from any previous parent first — a control can only have one visual
    /// parent in Avalonia, and adding one twice throws.
    /// </summary>
    private static void SyncChildren(
        AControls.Panel panel,
        AControls.Control[] desired,
        int offset)
    {
        // Fast path: everything already in place. Avoids detaching and
        // re-adding on routine state updates, which would steal focus/caret.
        if (panel.Children.Count == desired.Length + offset)
        {
            var inPlace = true;
            for (var index = 0; index < desired.Length; index++)
            {
                if (!ReferenceEquals(panel.Children[index + offset], desired[index]))
                {
                    inPlace = false;
                    break;
                }
            }

            if (inPlace)
            {
                return;
            }
        }

        foreach (var control in desired)
        {
            Detach(control);
        }

        while (panel.Children.Count > offset)
        {
            panel.Children.RemoveAt(panel.Children.Count - 1);
        }

        foreach (var control in desired)
        {
            panel.Children.Add(control);
        }
    }

    private static void Detach(AControls.Control control)
    {
        switch (control.Parent)
        {
            case AControls.Panel panel:
                panel.Children.Remove(control);
                break;
            case AControls.Border border when ReferenceEquals(border.Child, control):
                border.Child = null;
                break;
        }
    }

    private void ApplyLayout(
        Element element,
        LayoutNode layout,
        AControls.Control root)
    {
        var native = GetNativeControl(root);

        // Buttons size to their content, don't force width/height
        if (element.Widget is not MochiButton)
        {
            if (double.IsFinite(layout.Bounds.Width))
            {
                root.Width = layout.Bounds.Width;
            }

            if (double.IsFinite(layout.Bounds.Height))
            {
                root.Height = layout.Bounds.Height;
            }
        }

        if (element.Widget is AnimatedContent && layout.Children.Count > 0)
        {
            var childElement = element.Children[0];
            var childLayout = layout.Children[0];
            var childControl = _controls[childElement];
            childControl.Width = childLayout.Bounds.Width;
            childControl.Height = childLayout.Bounds.Height;
            ApplyLayout(childElement, childLayout, childControl);
            return;
        }

        if (native is not AControls.Panel panel)
        {
            return;
        }

        if (element.Widget is Scaffold && native is AControls.Canvas canvas)
        {
            ApplyScaffoldLayout(canvas, element, layout);
            return;
        }

        var childCount = Math.Min(element.Children.Count, layout.Children.Count);
        for (var index = 0; index < childCount; index++)
        {
            var childElement = element.Children[index];
            var childLayout = layout.Children[index];
            var childControl = _controls[childElement];

            if (panel is AControls.Canvas)
            {
                AControls.Canvas.SetLeft(childControl, childLayout.Bounds.X);
                AControls.Canvas.SetTop(childControl, childLayout.Bounds.Y);
            }

            ApplyLayout(childElement, childLayout, childControl);
        }
    }

    private void ApplyScaffoldLayout(
        AControls.Canvas canvas,
        Element element,
        LayoutNode layout)
    {
        var panelIndex = 0;

        for (var index = 0; index < element.Children.Count; index++)
        {
            var childElement = element.Children[index];
            var childLayout = layout.Children[index];

            if (childElement.Widget is Drawer { IsOpen: true } ||
                childElement.Widget is Dialog { IsOpen: true } ||
                childElement.Widget is BottomSheet { IsOpen: true })
            {
                var backdrop = canvas.Children[panelIndex++];
                backdrop.Width = layout.Bounds.Width;
                backdrop.Height = layout.Bounds.Height;
                AControls.Canvas.SetLeft(backdrop, 0);
                AControls.Canvas.SetTop(backdrop, 0);
            }

            var childControl = canvas.Children[panelIndex++];
            childControl.Width = childLayout.Bounds.Width;
            childControl.Height = childLayout.Bounds.Height;
            AControls.Canvas.SetLeft(childControl, childLayout.Bounds.X);
            AControls.Canvas.SetTop(childControl, childLayout.Bounds.Y);
            ApplyLayout(childElement, childLayout, childControl);
        }
    }

    private void UpdateAppBar(
        AppBar appBar,
        Element element,
        AControls.DockPanel dockPanel)
    {
        dockPanel.Children.Clear();

        // Leading (back button) - dock left
        if (appBar.ShowBackButton)
        {
            var back = CreateBackButton(appBar);
            AControls.DockPanel.SetDock(back, AControls.Dock.Left);
            dockPanel.Children.Add(back);
        }

        // Actions - dock right (must be before title for LastChildFill to work)
        if (appBar.Actions.Count > 0)
        {
            var actionsPanel = new AControls.StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(8, 0)
            };

            foreach (var action in appBar.Actions)
            {
                var actionElement = element.Children.FirstOrDefault(
                    c => c.Widget == action);
                if (actionElement is not null)
                {
                    actionsPanel.Children.Add(Render(actionElement));
                }
            }

            AControls.DockPanel.SetDock(actionsPanel, AControls.Dock.Right);
            dockPanel.Children.Add(actionsPanel);
        }

        // Title - last child fills remaining space
        var title = new AControls.TextBlock
        {
            Text = appBar.Title,
            Foreground = Brushes.White,
            FontSize = 20,
            FontWeight = AFontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(16, 0)
        };
        if (appBar.CenterTitle)
        {
            title.HorizontalAlignment = HorizontalAlignment.Center;
        }

        dockPanel.Children.Add(title);
    }

    private AControls.Button CreateBackButton(AppBar appBar)
    {
        var button = new AControls.Button
        {
            Content = "←",
            Background = Brushes.Transparent,
            Foreground = Brushes.White,
            Padding = new Thickness(8),
            FontSize = 20,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center
        };

        if (appBar.OnBack is not null)
        {
            button.Click += (_, _) => appBar.OnBack();
        }

        return button;
    }

    private void UpdateCardChildren(AControls.Panel panel, Element element)
    {
        // Reuse cached child controls — recreating them here left the old
        // controls parented to discarded panels and the next add threw
        // "already has a visual parent".
        UpdateChildren(panel, element);
    }

    private AControls.Border CreateAnimatedContent(Element element)
    {
        var child = element.Children[0];
        var control = Create(child);
        _controls[child] = control;
        return new AControls.Border
        {
            Child = control
        };
    }

    private AControls.Border CreateStatCard(Element element)
    {
        if (element.Widget is not StatCard stat)
        {
            return new AControls.Border();
        }

        return new AControls.Border
        {
            Padding = new Thickness(16),
            CornerRadius = new CornerRadius(8),
            Background = Brush(_theme.Surface),
            BorderBrush = Brush(_theme.Border),
            BorderThickness = new Thickness(1),
            MinWidth = 160,
            Child = new AControls.StackPanel
            {
                Spacing = 4,
                Children =
                {
                    new AControls.TextBlock
                    {
                        Text = stat.Label,
                        FontSize = 14,
                        Foreground = Brush(_theme.MutedText)
                    },
                    new AControls.TextBlock
                    {
                        Text = stat.Value,
                        FontSize = 28,
                        FontWeight = AFontWeight.Bold,
                        Foreground = Brush(_theme.Text)
                    },
                    new AControls.TextBlock
                    {
                        Text = stat.Change,
                        FontSize = 14,
                        Foreground = stat.Change.StartsWith('+')
                            ? new SolidColorBrush(Color.FromArgb(100, 255, 150, 100))
                            : new SolidColorBrush(Color.FromArgb(255, 255, 100, 100))
                    }
                }
            }
        };
    }

    private AControls.Border CreateErrorBoundary(Element element)
    {
        var child = element.Children[0];
        var control = Create(child);
        _controls[child] = control;
        return new AControls.Border
        {
            Child = control
        };
    }

    private void UpdateErrorBoundary(
        ErrorBoundary boundary,
        Element element,
        AControls.Border container)
    {
        if (boundary.HasError && boundary.Fallback is not null)
        {
            var fallbackControl = Create(element.Children[0]);
            _controls[element.Children[0]] = fallbackControl;
            container.Child = fallbackControl;
        }
        else
        {
            var childControl = Render(element.Children[0]);
            if (!ReferenceEquals(container.Child, childControl))
            {
                container.Child = childControl;
            }
        }
    }

    private AControls.Border CreateAnimatedWidget(Element element)
    {
        var child = element.Children[0];
        var control = Create(child);
        _controls[child] = control;
        return new AControls.Border
        {
            Child = control
        };
    }

    private void UpdateAnimatedWidget(
        AnimatedWidget animated,
        Element element,
        AControls.Border container)
    {
        var childControl = Render(element.Children[0]);
        if (!ReferenceEquals(container.Child, childControl))
        {
            container.Child = childControl;
        }

        // Apply opacity
        container.Opacity = animated.Opacity;

        // Apply translation and scale via render transform
        var transform = new TransformGroup();
        if (animated.TranslateX != 0 || animated.TranslateY != 0)
        {
            transform.Children.Add(new TranslateTransform(
                animated.TranslateX,
                animated.TranslateY));
        }

        if (animated.Scale != 1.0)
        {
            transform.Children.Add(new ScaleTransform(
                animated.Scale,
                animated.Scale));
        }

        container.RenderTransform = transform.Children.Count > 0
            ? transform
            : null;
    }

    private void UpdateAnimatedContent(
        AnimatedContent animated,
        Element element,
        AControls.Border container)
    {
        var childControl = CreateFresh(element.Children[0]);
        container.Child = childControl;

        Animate(container, animated.Transition);
    }

    private AControls.Control CreateFresh(Element element)
    {
        var control = Create(element);
        _controls[element] = control;

        if (GetNativeControl(control) is AControls.Panel panel)
        {
            foreach (var child in element.Children)
            {
                panel.Children.Add(CreateFresh(child));
            }
        }

        Update(element, control);
        return control;
    }

    private static void Animate(
        AControls.Control control,
        NavigationTransition transition)
    {
        if (transition == NavigationTransition.None)
        {
            return;
        }

        control.Opacity = 0;
        control.RenderTransform = transition switch
        {
            NavigationTransition.Slide => new TranslateTransform(32, 0),
            NavigationTransition.Scale => new ScaleTransform(0.92, 0.92),
            _ => null
        };

        var progress = 0;
        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };
        timer.Tick += (_, _) =>
        {
            progress++;
            var value = Math.Min(1, progress / 12d);
            control.Opacity = value;
            if (control.RenderTransform is TranslateTransform slide)
            {
                slide.X = 32 * (1 - value);
            }
            else if (control.RenderTransform is ScaleTransform scale)
            {
                var current = 0.92 + (0.08 * value);
                scale.ScaleX = current;
                scale.ScaleY = current;
            }

            if (progress >= 12)
            {
                timer.Stop();
                control.RenderTransform = null;
            }
        };
        timer.Start();
    }

    private AControls.StackPanel CreateNavigationBar(
        Element element,
        bool horizontal)
    {
        var panel = new AControls.StackPanel
        {
            Orientation = horizontal
                ? Orientation.Horizontal
                : Orientation.Vertical,
            Spacing = 8,
            Background = Brush(_theme.Surface)
        };

        if (element.Widget is NavigationBar bar)
        {
            UpdateNavigationBar(panel, bar, horizontal);
        }
        else if (element.Widget is NavigationRail rail)
        {
            UpdateNavigationBar(panel, rail, horizontal);
        }

        return panel;
    }

    private void UpdateNavigationBar(
        AControls.Panel panel,
        NavigationBar navigationBar,
        bool horizontal) =>
        UpdateNavigationItems(
            panel,
            navigationBar.EffectiveItems,
            navigationBar.SelectedIndex,
            navigationBar.OnChanged);

    private void UpdateNavigationBar(
        AControls.Panel panel,
        NavigationRail navigationRail,
        bool horizontal) =>
        UpdateNavigationItems(
            panel,
            navigationRail.EffectiveItems,
            navigationRail.SelectedIndex,
            navigationRail.OnChanged);

    private void UpdateAdaptiveNavigation(
        AControls.StackPanel panel,
        AdaptiveNavigation navigation)
    {
        var isMobile = _viewportWidth < navigation.Breakpoint;
        panel.Orientation = isMobile
            ? Orientation.Horizontal
            : Orientation.Vertical;

        if (isMobile)
        {
            // Mobile: fill width, items evenly distributed
            panel.HorizontalAlignment = HorizontalAlignment.Stretch;
            panel.VerticalAlignment = VerticalAlignment.Bottom;
        }
        else
        {
            // Desktop: natural width as side rail
            panel.HorizontalAlignment = HorizontalAlignment.Left;
            panel.VerticalAlignment = VerticalAlignment.Top;
        }

        UpdateNavigationItems(
            panel,
            navigation.EffectiveItems,
            navigation.SelectedIndex,
            navigation.OnChanged);
    }

    private void UpdateNavigationItems(
        AControls.Panel panel,
        IReadOnlyList<string> items,
        int selectedIndex,
        Action<int>? onChanged)
    {
        while (panel.Children.Count > 0)
        {
            panel.Children.RemoveAt(panel.Children.Count - 1);
        }

        var isHorizontal = panel is AControls.StackPanel stackPanel &&
                           stackPanel.Orientation == Orientation.Horizontal;

        for (var index = 0; index < items.Count; index++)
        {
            var itemIndex = index;
            panel.Children.Add(new AControls.Button
            {
                Content = index == selectedIndex
                    ? $"● {items[index]}"
                    : items[index],
                Background = index == selectedIndex
                    ? Brush(_theme.Primary)
                    : Brushes.Transparent,
                Foreground = index == selectedIndex
                    ? Brushes.White
                    : Brush(_theme.MutedText),
                Padding = new Thickness(12, 8),
                CornerRadius = new CornerRadius(0),
                HorizontalAlignment = isHorizontal
                    ? HorizontalAlignment.Stretch
                    : HorizontalAlignment.Left,
                HorizontalContentAlignment = isHorizontal
                    ? HorizontalAlignment.Center
                    : HorizontalAlignment.Left
            }.Also(button => button.Click += (_, _) => onChanged?.Invoke(itemIndex)));
        }
    }

    private void UpdateDrawer(AControls.Panel panel, Element element)
    {
        UpdateChildren(panel, element);
    }

    private void UpdateScaffoldChildren(
        AControls.Panel panel,
        Element element)
    {
        while (panel.Children.Count > 0)
        {
            panel.Children.RemoveAt(panel.Children.Count - 1);
        }

        foreach (var child in element.Children)
        {
            if (child.Widget is Drawer drawer && drawer.IsOpen)
            {
                panel.Children.Add(new AControls.Button
                {
                    Background = Brush(new UiColor(0, 0, 0, 90)),
                    BorderThickness = new Thickness(0)
                }.Also(backdrop => backdrop.Click +=
                    (_, _) => drawer.OnClose?.Invoke()));
            }
            else if (child.Widget is Dialog dialog && dialog.IsOpen)
            {
                panel.Children.Add(new AControls.Button
                {
                    Background = Brush(new UiColor(0, 0, 0, 110)),
                    BorderThickness = new Thickness(0)
                }.Also(backdrop => backdrop.Click +=
                    (_, _) => dialog.OnClose?.Invoke()));
            }
            else if (child.Widget is BottomSheet sheet && sheet.IsOpen)
            {
                panel.Children.Add(new AControls.Button
                {
                    Background = Brush(new UiColor(0, 0, 0, 110)),
                    BorderThickness = new Thickness(0)
                }.Also(backdrop => backdrop.Click +=
                    (_, _) => sheet.OnClose?.Invoke()));
            }
            panel.Children.Add(Render(child));
        }
    }

    private AControls.Grid CreatePasswordField(Element element)
    {
        _passwordVisibility[element] = false;

        var textBox = new AControls.TextBox
        {
            Height = 40,
            Padding = new Thickness(12, 8),
            PasswordChar = '•',
            Background = Brush(_theme.Surface),
            Foreground = Brush(_theme.Text),
            BorderBrush = Brush(_theme.Border),
            BorderThickness = new Thickness(1),
            Focusable = true,
            IsTabStop = true,
            IsHitTestVisible = true
        };

        textBox.TextChanged += (_, _) =>
        {
            if (_updateDepth > 0)
            {
                return;
            }

            if (element.Widget is PasswordField currentPasswordField)
            {
                currentPasswordField.OnChanged?.Invoke(textBox.Text ?? string.Empty);
            }
        };

        var revealButton = new AControls.Button
        {
            Content = "👁",
            Width = 44,
            Height = 40
        };
        revealButton.Click += (_, _) =>
        {
            _passwordVisibility[element] = !_passwordVisibility[element];
            UpdatePasswordField(
                (AControls.Grid)_controls[element],
                element,
                (PasswordField)element.Widget);
        };

        var grid = new AControls.Grid
        {
            MinWidth = 240,
            ColumnDefinitions = new AControls.ColumnDefinitions("*,Auto")
        };
        grid.Children.Add(textBox);
        grid.Children.Add(revealButton);
        AControls.Grid.SetColumn(revealButton, 1);
        return grid;
    }

    private void UpdatePasswordField(
        AControls.Grid grid,
        Element element,
        PasswordField passwordField)
    {
        if (grid.Children[0] is not AControls.TextBox textBox ||
            grid.Children[1] is not AControls.Button revealButton)
        {
            return;
        }

        if (textBox.Text != passwordField.Value)
        {
            textBox.Text = passwordField.Value;
        }

        textBox.PlaceholderText = passwordField.Placeholder;
        var isRevealed = _passwordVisibility.GetValueOrDefault(element);
        textBox.PasswordChar = isRevealed ? '\0' : '•';
        revealButton.Content = isRevealed
            ? Glyph(IconKind.VisibilityOff)
            : Glyph(IconKind.Visibility);
        revealButton.IsVisible = passwordField.ShowRevealButton;
    }

    private void UpdateDialog(
        AControls.Panel panel,
        Dialog dialog,
        Element element)
    {
        while (panel.Children.Count > 0)
        {
            panel.Children.RemoveAt(panel.Children.Count - 1);
        }

        panel.Children.Add(new AControls.TextBlock
        {
            Text = dialog.Title,
            FontSize = 20,
            FontWeight = AFontWeight.Bold,
            Foreground = Brush(_theme.Text)
        });

        // Children go after the title (offset 1) and reuse cached controls
        UpdateChildrenFromOffset(panel, element.Children, offset: 1);
    }

    private void UpdateTooltip(
        AControls.Panel panel,
        Tooltip tooltip,
        Element element)
    {
        UpdateChildren(panel, element);

        if (element.Children.Count > 0)
        {
            AControls.ToolTip.SetTip(Render(element.Children[0]), tooltip.Message);
        }
    }

    private void UpdateChildrenFromOffset(
        AControls.Panel panel,
        IList<Element> children,
        int offset)
    {
        var desired = new AControls.Control[children.Count];
        for (var index = 0; index < children.Count; index++)
        {
            desired[index] = Render(children[index]);
        }

        SyncChildren(panel, desired, offset);
    }

    private static AControls.StackPanel CreatePanel(Orientation orientation) =>
        new()
        {
            Orientation = orientation,
            Spacing = 12
        };

    private SolidColorBrush Brush(UiColor color) =>
        new(Color.FromArgb(color.Alpha, color.Red, color.Green, color.Blue));

    private static string Glyph(IconKind kind) =>
        kind switch
        {
            IconKind.Add => "+",
            IconKind.Close => "×",
            IconKind.Menu => "≡",
            IconKind.Settings => "⚙",
            IconKind.Visibility => "◉",
            IconKind.VisibilityOff => "⊘",
            IconKind.Home => "⌂",
            IconKind.Search => "⌕",
            IconKind.ArrowBack => "‹",
            IconKind.More => "⋯",
            _ => "?"
        };

    private static Bitmap? LoadBitmap(string source)
    {
        try
        {
            return File.Exists(source)
                ? new Bitmap(source)
                : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static AControls.Control ApplyModifier(
        AControls.Control control,
        Modifier modifier)
    {
        ApplyModifierProperties(control, modifier);

        var padding = modifier.Insets;
        if (padding is { Left: 0, Top: 0, Right: 0, Bottom: 0 })
        {
            return control;
        }

        return new AControls.Border
        {
            Padding = new Thickness(padding.Left, padding.Top, padding.Right, padding.Bottom),
            Child = control,
            HorizontalAlignment = control.HorizontalAlignment,
            VerticalAlignment = control.VerticalAlignment
        };
    }

    private static void UpdateModifier(AControls.Control control, Modifier modifier)
    {
        ApplyModifierProperties(control, modifier);

        if (control is AControls.Border border)
        {
            var padding = modifier.Insets;
            border.Padding = new Thickness(padding.Left, padding.Top, padding.Right, padding.Bottom);
        }
    }

    private static void ApplyButtonVariant(
        AControls.Button button,
        ButtonVariant variant,
        bool isEnabled)
    {
        if (!isEnabled)
        {
            button.Background = Brushes.Gray;
            button.Foreground = Brushes.DarkGray;
            return;
        }

        switch (variant)
        {
            case ButtonVariant.Primary:
                button.Background = new SolidColorBrush(Color.FromRgb(45, 93, 171));
                button.Foreground = Brushes.White;
                break;
            case ButtonVariant.Secondary:
                button.Background = new SolidColorBrush(Color.FromRgb(230, 230, 235));
                button.Foreground = new SolidColorBrush(Color.FromRgb(45, 93, 171));
                break;
            case ButtonVariant.Danger:
                button.Background = new SolidColorBrush(Color.FromRgb(180, 45, 45));
                button.Foreground = Brushes.White;
                break;
            case ButtonVariant.Ghost:
                button.Background = Brushes.Transparent;
                button.Foreground = new SolidColorBrush(Color.FromRgb(45, 93, 171));
                break;
        }
    }

    private static void ApplyModifierProperties(AControls.Control control, Modifier modifier)
    {
        control.HorizontalAlignment = ToHorizontalAlignment(modifier.HorizontalAlignment);
        control.VerticalAlignment = ToVerticalAlignment(modifier.VerticalAlignment);

        if (modifier.FillMaxWidth)
        {
            control.HorizontalAlignment = HorizontalAlignment.Stretch;
        }

        if (modifier.FillMaxHeight)
        {
            control.VerticalAlignment = VerticalAlignment.Stretch;
        }
    }

    private static AControls.Control GetNativeControl(AControls.Control control) =>
        control is AControls.Border { Child: not null } border
            ? border.Child
            : control;

    private static bool HasWrapper(AControls.Control control) =>
        control is AControls.Border { Child: not null };

    private static bool NeedsWrapper(Widget widget)
    {
        var padding = widget.Layout.Insets;
        return padding is not { Left: 0, Top: 0, Right: 0, Bottom: 0 };
    }

    private static HorizontalAlignment ToHorizontalAlignment(LayoutAlignment alignment) =>
        alignment switch
        {
            LayoutAlignment.Center => HorizontalAlignment.Center,
            LayoutAlignment.End => HorizontalAlignment.Right,
            LayoutAlignment.Stretch => HorizontalAlignment.Stretch,
            _ => HorizontalAlignment.Left
        };

    private static VerticalAlignment ToVerticalAlignment(LayoutAlignment alignment) =>
        alignment switch
        {
            LayoutAlignment.Center => VerticalAlignment.Center,
            LayoutAlignment.End => VerticalAlignment.Bottom,
            LayoutAlignment.Stretch => VerticalAlignment.Stretch,
            _ => VerticalAlignment.Top
        };
}
