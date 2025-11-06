# UnityProjectAnalyzer

A .NET 7 console tool that analyzes a Unity project folder and produces:

1. **Scene hierarchy dumps** for each `.unity` file  
2. **List of unused C# scripts** (`UnusedScripts.csv`)  

No Unity Editor required.

---

## 📦 Build

```bash
dotnet restore
dotnet build -c Release
