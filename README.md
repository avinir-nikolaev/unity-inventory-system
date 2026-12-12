<picture>
  <source media="(max-width: 650px)" srcset="Docs~/cover-mobile.svg">
  <img src="Docs~/cover.svg" width="100%" alt="Stack inventory">
</picture>

Fixed-slot inventory with per-item limits, deterministic stacking and all-or-nothing transfers.

[![Core checks](https://github.com/avinir-nikolaev/unity-inventory-system/actions/workflows/checks.yml/badge.svg)](https://github.com/avinir-nikolaev/unity-inventory-system/actions/workflows/checks.yml)

### Transfer three pears

![Three pears move into the chest. The total stays at seven.](Docs~/motion.svg)

Three pears move into the chest. The total stays at seven.

### Try it

Add the following Git URL in Unity 6 → Window → Package Manager → Install package from git URL.

`https://github.com/avinir-nikolaev/unity-inventory-system.git#v1.0.0`

```csharp
using Avinir.Inventory;

var items = new System.Collections.Generic.Dictionary<string, int> { ["pear"] = 4 };
var bag = new Inventory(3, items);
var chest = new Inventory(1, items);
bag.TryAdd("pear", 7);
bag.TransferTo(chest, "pear", 3);
```

### Why two passes?

With a stack limit of four, picking up seven pears creates stacks of four and three. Moving three into a chest clears the second slot. If the chest has room for just one more, a request to move two leaves both inventories unchanged.

The catalog is copied at construction. Map ScriptableObject IDs to limits once when loading a scene. Read slots by index to refresh existing views. Each operation scans a fixed array in O(slots) time and assumes a single game thread.

### Verify

Run `dotnet run --project Checks~` with the .NET 10 SDK from a checkout. The [checks](Checks~/Program.cs) compile the same [source](Runtime/Inventory.cs) as the Unity assembly. Unity skips folders ending in `~`.

[More Unity projects](https://github.com/avinir-nikolaev)
