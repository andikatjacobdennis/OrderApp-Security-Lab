# OrderApp security lab

> **Warning: this repository contains security problems on purpose.** It is a training repo for video 10 of the
> [Azure DevOps Tutorial](https://github.com/andikatjacobdennis/Azure-DevOps-Tutorial-Interview-Questions):
> security and compliance. Do not copy this code into a real app.

The planted problems, and where the video finds them:

| Problem | Found by |
| --- | --- |
| `Newtonsoft.Json` 12.0.1, an old version with a known security problem | Dependabot alerts and security updates |
| `ReceiptsController` builds a file path from the address (path traversal) | CodeQL code scanning |
| A fake storage key in a settings file (never pushed) | Secret scanning push protection |

The fake key is random text in the right shape. It does not work anywhere.

Run it:

```powershell
dotnet test OrderApp.slnx
dotnet run --project src/OrderApp
```

Then open `http://localhost:5253/receipts?name=1001.txt`.
