# Forms

Building forms with Mochi's input controls and validation.

## Text Inputs

### TextField

```csharp
var email = UseState("");

TextField(
    email.Value,
    "Email address",
    value => email.Value = value);
```

### PasswordField

```csharp
var password = UseState("");

PasswordField(
    password.Value,
    "Password",
    value => password.Value = value);
```

With reveal button disabled:

```csharp
PasswordField(
    password.Value,
    "Password",
    value => password.Value = value,
    showRevealButton: false);
```

## Selection Controls

### Checkbox

```csharp
var accepted = UseState(false);

Checkbox(
    accepted.Value,
    "Accept terms",
    value => accepted.Value = value);
```

### Switch

```csharp
var notifications = UseState(true);

Switch(
    notifications.Value,
    "Enable notifications",
    value => notifications.Value = value);
```

### RadioButton

```csharp
var selected = UseState(0);

RadioButton(
    selected.Value == 0,
    "Option A",
    "group1",
    _ => selected.Value = 0);

RadioButton(
    selected.Value == 1,
    "Option B",
    "group1",
    _ => selected.Value = 1);
```

### Select

```csharp
var selected = UseState(0);

Select(
    selected.Value,
    value => selected.Value = value,
    "Personal",
    "Business",
    "Education");
```

## Range Inputs

### Slider

```csharp
var volume = UseState(50);

Slider(
    volume.Value,
    0,      // Minimum
    100,    // Maximum
    value => volume.Value = (int)value);
```

## Date and Time

### DatePicker

```csharp
var date = UseState<DateTime?>(DateTime.Today);

DatePicker(
    date.Value,
    value => date.Value = value);
```

### TimePicker

```csharp
var time = UseState<TimeSpan?>(TimeSpan.FromHours(9));

TimePicker(
    time.Value,
    value => time.Value = value);
```

### Calendar

```csharp
var selectedDate = UseState<DateTime?>(DateTime.Today);

Calendar(
    selectedDate.Value,
    value => selectedDate.Value = value);
```

## Complete Form Example

## FormController and Wizard State

For multi-step forms, keep field state and validation in an explicit
`FormController`:

```csharp
var form = new FormController();
var name = form.Field("name", "")
    .AddValidator(value =>
        string.IsNullOrWhiteSpace(value) ? "Name is required." : null);
var email = form.Field("email", "")
    .AddValidator(value =>
        value.Contains('@') ? null : "Enter a valid email.");

if (form.Validate())
{
    // Continue to the next step.
}
```

Fields expose `Value`, `Error`, `IsTouched` and `IsDirty`. Async validators and
`SubmitAsync` are available for server-side checks:

```csharp
await form.SubmitAsync(async () =>
{
    await SaveAsync(name.Value, email.Value);
});
```

Use `FormWizardController` for survey-like flows:

```csharp
var wizard = new FormWizardController(3);
wizard.Next(form.Validate);
wizard.Back();
```

The `Form` widget groups the visual fields without hiding the controller:

```csharp
Form(
    form,
    TextField(name.Value, "Name", value => name.SetValue(value)),
    Button("Continue", () => wizard.Next(form.Validate)));
```

## Complete Form Example

```csharp
public sealed class RegistrationPage : Component
{
    public override Widget Build()
    {
        var name = UseState("");
        var email = UseState("");
        var password = UseState("");
        var accepted = UseState(false);
        var message = UseState("");

        return Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24)
                .Center(),
            Text("Register", 28),
            TextField(name.Value, "Full name", v => name.Value = v),
            TextField(email.Value, "Email", v => email.Value = v),
            PasswordField(password.Value, "Password", v => password.Value = v),
            Checkbox(
                accepted.Value,
                "I accept the terms",
                v => accepted.Value = v),
            Button(
                "Register",
                () =>
                {
                    if (string.IsNullOrWhiteSpace(name.Value))
                        message.Value = "Name is required";
                    else if (string.IsNullOrWhiteSpace(email.Value))
                        message.Value = "Email is required";
                    else if (!accepted.Value)
                        message.Value = "You must accept the terms";
                    else
                        message.Value = "Registration successful!";
                }),
            Text(message.Value, 14));
    }
}
```

## Validation with MVVM

For complex forms, use MVVM validation:

```csharp
public sealed class LoginViewModel : ViewModel
{
    private string _email = "";
    public string Email
    {
        get => _email;
        set
        {
            if (SetProperty(ref _email, value))
                ValidateProperty(nameof(Email));
        }
    }

    protected override Validator? Validator { get; } = new Validator()
        .Required(nameof(Email))
        .Email(nameof(Email));
}
```

See [MVVM guide](mvvm.md) for details.

## Best Practices

1. **Use controlled inputs** — always bind to state
2. **Provide placeholders** — hint at expected format
3. **Show validation errors** — below the field
4. **Disable submit** — until form is valid
5. **Reset on success** — clear fields after submission
