# Mochi.UI.Animation

Animations and gestures for Mochi UI.

## Installation

```bash
dotnet add package Mochi.UI.Animation
```

## What's Inside

### AnimationController

Controls animation timing and state:

```csharp
var controller = new AnimationController(
    duration: TimeSpan.FromMilliseconds(300),
    easing: Easing.EaseOut,
    onUpdate: progress => Console.WriteLine($"Progress: {progress}"),
    onComplete: () => Console.WriteLine("Done!"));

// Call on each frame
while (controller.Tick()) { /* render */ }
```

### Animation&lt;T&gt;

Generic animation that interpolates between values:

```csharp
var fade = new Animation<double>(
    from: 0,
    to: 1,
    duration: TimeSpan.FromMilliseconds(300),
    easing: Easing.EaseOut,
    interpolate: Interpolation.Lerp);

fade.Update(elapsed);
var currentValue = fade.Current; // 0.0 to 1.0
```

### Easing Functions

```csharp
Easing.Linear
Easing.EaseIn
Easing.EaseOut
Easing.EaseInOut
Easing.EaseOutBack
Easing.EaseOutBounce
```

### Animation Presets

```csharp
AnimationPresets.FadeIn()
AnimationPresets.FadeOut()
AnimationPresets.SlideInLeft()
AnimationPresets.SlideInRight()
AnimationPresets.SlideInUp()
AnimationPresets.ScaleIn()
AnimationPresets.ScaleOut()
AnimationPresets.Bounce()
```

### Gestures

```csharp
GestureDetector(
    onTap: () => Console.WriteLine("Tapped"),
    onDoubleTap: () => Console.WriteLine("Double tapped"),
    onLongPress: () => Console.WriteLine("Long pressed"),
    onSwipe: dir => Console.WriteLine($"Swiped {dir}"),
    child: Text("Interact with me"));
```

## Key Types

| Type | Description |
|------|-------------|
| `AnimationController` | Controls animation timing |
| `Animation<T>` | Generic value interpolation |
| `Easing` | Easing functions |
| `AnimationPresets` | Common animation effects |
| `GestureDetector` | Detects touch gestures |
| `GestureEvent` | Gesture event data |
| `Interpolation` | Value interpolation helpers |

## Dependencies

- `Mochi.UI.Core`
