using Mochi.UI.Animation;

namespace Mochi.UI.Tests;

public sealed class AnimationTests
{
    [Fact]
    public void Linear_easing_returns_input()
    {
        Assert.Equal(0.5, Easing.Linear(0.5));
        Assert.Equal(1.0, Easing.Linear(1.0));
    }

    [Fact]
    public void EaseIn_accelerates()
    {
        Assert.True(Easing.EaseIn(0.5) < 0.5);
        Assert.Equal(1.0, Easing.EaseIn(1.0));
    }

    [Fact]
    public void EaseOut_decelerates()
    {
        Assert.True(Easing.EaseOut(0.5) > 0.5);
        Assert.Equal(1.0, Easing.EaseOut(1.0));
    }

    [Fact]
    public void EaseInOut_is_symmetric()
    {
        Assert.True(Easing.EaseInOut(0.25) < 0.25);
        Assert.True(Easing.EaseInOut(0.75) > 0.75);
    }

    [Fact]
    public void Lerp_interpolates_between_values()
    {
        Assert.Equal(0.0, Interpolation.Lerp(0.0, 100.0, 0.0));
        Assert.Equal(50.0, Interpolation.Lerp(0.0, 100.0, 0.5));
        Assert.Equal(100.0, Interpolation.Lerp(0.0, 100.0, 1.0));
    }

    [Fact]
    public void Animation_returns_from_at_start()
    {
        var animation = new Animation<double>(0, 100, TimeSpan.FromSeconds(1));
        animation.Update(TimeSpan.Zero);

        Assert.Equal(0, animation.Current);
    }

    [Fact]
    public void Animation_returns_to_at_end()
    {
        var animation = new Animation<double>(0, 100, TimeSpan.FromSeconds(1));
        animation.Update(TimeSpan.FromSeconds(2));

        Assert.Equal(100, animation.Current);
    }

    [Fact]
    public void Animation_interpolates_midway()
    {
        var animation = new Animation<double>(
            0, 100, TimeSpan.FromSeconds(1),
            interpolate: Interpolation.Lerp);
        animation.Update(TimeSpan.FromMilliseconds(500));

        Assert.Equal(50, animation.Current, 1);
    }

    [Fact]
    public void Animation_with_easing_uses_eased_progress()
    {
        var animation = new Animation<double>(
            0, 100, TimeSpan.FromSeconds(1),
            easing: Easing.EaseIn,
            interpolate: Interpolation.Lerp);
        animation.Update(TimeSpan.FromMilliseconds(500));

        // EaseIn(0.5) = 0.25, so value should be 25
        Assert.Equal(25, animation.Current, 1);
    }

    [Fact]
    public void AnimationController_completes_after_duration()
    {
        var completed = false;
        var controller = new AnimationController(
            TimeSpan.FromMilliseconds(1),
            onComplete: () => completed = true);

        // Wait for duration to pass
        Thread.Sleep(10);
        var stillRunning = controller.Tick();

        Assert.False(stillRunning);
        Assert.True(controller.IsCompleted);
        Assert.True(completed);
    }

    [Fact]
    public void AnimationController_stop_prevents_updates()
    {
        var controller = new AnimationController(TimeSpan.FromSeconds(10));
        controller.Stop();

        Assert.False(controller.Tick());
        Assert.False(controller.IsRunning);
    }

    [Fact]
    public void FadeIn_preset_fades_from_zero()
    {
        var fade = AnimationPresets.FadeIn();
        fade.Update(TimeSpan.Zero);

        Assert.Equal(0, fade.Current);
    }

    [Fact]
    public void SlideInLeft_preset_starts_off_screen()
    {
        var slide = AnimationPresets.SlideInLeft();
        slide.Update(TimeSpan.Zero);

        Assert.Equal(-100, slide.Current);
    }

    [Fact]
    public void GestureDetector_preserves_child()
    {
        var child = new Mochi.UI.Controls.Text("Hello");
        var detector = new GestureDetector(
            Child: child,
            OnTap: () => { });

        Assert.Same(child, detector.Child);
        Assert.Single(detector.GetChildren());
    }

    [Fact]
    public void GestureEvent_carries_data()
    {
        var gesture = new GestureEvent(
            GestureType.Swipe,
            X: 100,
            Y: 200,
            Direction: SwipeDirection.Left);

        Assert.Equal(GestureType.Swipe, gesture.Type);
        Assert.Equal(100, gesture.X);
        Assert.Equal(SwipeDirection.Left, gesture.Direction);
    }
}
