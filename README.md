# leoschweiger Unity Core

Personal Unity utilities, extensions and editor tools.

## Install

Package Manager > + > Add package from git URL:

```
https://github.com/leoschweiger/leo-unity-core.git
```

## Local development

Reference the folder from a dev project's `Packages/manifest.json`:

```json
"com.leoschweiger.core": "file:../../leo-unity-core"
```

## Layout

- `Runtime/` - code that ships in builds (namespace `leoschweiger.Core`)
- `Editor/` - editor-only code (namespace `leoschweiger.Core.Editor`)
