# LoginMvvm

Demonstrates MVVM with Mochi UI:

- `LoginViewModel` with observable properties
- `RelayCommand` for login/logout
- `AsyncRelayCommand` for async authentication
- `ViewModel` base with `IsBusy` and `ErrorMessage`
- Reactive UI updates via `PropertyChanged`

```bash
dotnet run --project samples/LoginMvvm
```

Credentials: `admin@test.com` / `password`
