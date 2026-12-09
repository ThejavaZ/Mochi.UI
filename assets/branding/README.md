# Mochi.UI Branding

Brand assets for Mochi.UI.

## Files

- `logo.svg` — Primary logo
- `logo-dark.svg` — Logo for dark backgrounds
- `logo-light.svg` — Logo for light backgrounds
- `icon.svg` — App icon / favicon
- `banner.png` — Social media banner

## Usage

### In README

```markdown
![Mochi.UI Logo](assets/branding/logo.svg)
```

### As Favicon

```html
<link rel="icon" href="assets/branding/icon.svg" />
```

### In NuGet

Reference in `.csproj`:

```xml
<PackageIcon>icon.png</PackageIcon>
```

## Guidelines

- Maintain aspect ratio
- Use SVG when possible for scalability
- Keep padding around the logo
- Don't distort or rotate the logo
- Use dark logo on light backgrounds, light logo on dark backgrounds
