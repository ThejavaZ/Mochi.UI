# Mochi.UI Branding

Brand assets for Mochi.UI.

## Files

| File | Description |
|------|-------------|
| `logo.webp` | Primary logo (light background) |
| `logo-dark.webp` | Logo for dark backgrounds |
| `icon.webp` | App icon / favicon |
| `banner.webp` | Social media banner |
| `banner-dark.webp` | Banner for dark backgrounds |
| `social-preview.webp` | Open Graph social preview |
| `linkedin.webp` | LinkedIn banner |
| `nuget-icon.webp` | NuGet package icon |
| `mochi-ui-nuget-icon-128.png` | NuGet icon 128x128 |
| `mochi-ui-nuget-icon-512.png` | NuGet icon 512x512 |

## Usage

### In README

```markdown
![Mochi.UI Logo](assets/branding/logo.webp)
```

### As Favicon

```html
<link rel="icon" href="assets/branding/icon.webp" />
```

### In NuGet

Reference in `.csproj`:

```xml
<PackageIcon>icon.png</PackageIcon>
<None Include="..\..\assets\branding\mochi-ui-nuget-icon-128.png"
      Pack="true" PackagePath="icon.png" />
```

### Social Media

Use `social-preview.webp` for Open Graph tags:

```html
<meta property="og:image" content="assets/branding/social-preview.webp" />
```

## Guidelines

- Maintain aspect ratio
- Use SVG when possible for scalability
- Keep padding around the logo
- Don't distort or rotate the logo
- Use dark logo on light backgrounds, light logo on dark backgrounds
