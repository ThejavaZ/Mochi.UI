# ADR-0014: Forms, Validation and Wizard Navigation

## Status

Accepted

## Context

The `MyApp` survey project demonstrates the next important Mochi.UI scenario:
a multi-step application form with text input, numeric input, dropdowns,
validation, shared model state, navigation between steps and a final summary.

Mochi already provides `TextField`, `PasswordField`, `Select`, `DatePicker`,
`TimePicker`, `Checkbox`, `RadioButton`, `UseState`, MVVM and a `Validator`.
However, these pieces are not yet integrated into a form experience:

- fields do not expose a common label, helper text or error presentation;
- validation rules are not connected to field state;
- there is no touched/dirty/valid form state;
- there is no standard submit and step-validation flow;
- `Select` only supports strings;
- a multi-step survey must currently coordinate integer indexes manually.

## Decision

Add a lightweight forms layer that keeps validation and navigation explicit:

1. Add `FormState`/`FormController` for field values, touched/dirty state,
   validation errors, submit state and cross-field validation.
2. Integrate the existing MVVM `Validator` instead of creating a second
   validation-rule language. Validation must support required, format, range,
   custom and asynchronous rules.
3. Extend input widgets with common presentation properties:
   `Label`, `HelperText`, `ErrorText`, `IsRequired`, `IsEnabled`,
   `IsReadOnly`, `InputKind` and `MaxLength`, while preserving existing
   constructors and callbacks.
4. Add a `Form` composition widget that groups fields and exposes a clear
   submit/validation boundary. It must not hide application state or create
   an implicit service locator.
5. Add a `FormWizard`/step controller for multi-step flows:
   current step, next, back, step validation, completion and shared model
   state. It is a convenience layer over `NavigationService`, not a second
   router.
6. Preserve the idiomatic C# approach:

```csharp
var form = UseForm(new StudentForm());

return Form(
    TextField(
        form.Value.Name,
        label: "Name",
        errorText: form.Error("Name"),
        onChanged: form.Value.SetName),
    Button("Continue", () =>
    {
        if (form.Validate("Name"))
        {
            wizard.Next();
        }
    }));
```

7. Forms must support desktop UX: focus the first invalid field, expose
   accessibility labels and errors, support keyboard navigation, and scroll
   invalid fields into view when the host supports it.

## Consequences

### Positive

- Flutter-style survey applications become a first-class Mochi scenario.
- Validation remains reusable from ViewModels and components.
- Multi-step flows no longer require duplicated integer-index plumbing.
- Error presentation and accessibility become consistent across controls.

### Negative

- Form state adds lifecycle and validation complexity.
- Async validation requires cancellation and stale-result protection.
- A generic typed `Select<T>` requires careful API design to preserve the
  current string-based overload.

## Alternatives Considered

1. **Keep validation entirely inside page components** — rejected: duplicates
   touched state, error rendering and submit behavior.
2. **Use only a third-party validation package** — deferred: the core contract
   should not require an external dependency.
3. **Make every form step a separate route** — rejected as the default:
   wizard state should remain local and can opt into routes when deep links are
   required.

## Exit Criteria

`MyApp` can be recreated with a typed student model, two validated form steps,
back navigation, a summary page and no manual `Map<String, dynamic>` plumbing.
The implementation must include field-state, validation, async cancellation,
accessibility and wizard regression tests.

### Implementation status

The reusable foundation is implemented: `FormController`, typed
`FormField<T>`, synchronous and asynchronous validation, cancellation-safe
submission, `FormWizardController`, the `Form` composition widget and common
`TextField` presentation properties. The complete `MyApp` migration remains
the next integration sample: typed `Select<T>`, first-invalid-field focus,
and host-level accessibility/error announcement are still required to close
the full exit criteria.
