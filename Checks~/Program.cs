using System;
using Avinir.Inventory;

var items = new System.Collections.Generic.Dictionary<string, int> { ["pear"] = 4 };
var bag = new Inventory(3, items);
var chest = new Inventory(1, items);
bag.TryAdd("pear", 7);
bag.TransferTo(chest, "pear", 3);

Check(bag.Count("pear") == 4 && chest.Count("pear") == 3, "transfer");
Check(!bag.TransferTo(chest, "pear", 2) && bag.Count("pear") == 4, "rollback");
Check(!bag.TryAdd("pear", 9) && bag[1].Count == 0, "overflow");
Check(!bag.TryRemove("pear", 5) && !bag.TryAdd("unknown", 1), "invalid requests");
var rng = new Random(42);
for (int i = 0; i < 10000; i++)
{
    int n = rng.Next(1, 6);
    if (rng.Next(2) == 0) bag.TransferTo(chest, "pear", n);
    else chest.TransferTo(bag, "pear", n);
    Check(bag.Count("pear") + chest.Count("pear") == 7, "conservation");
    Check(chest[0].Count <= 4, "stack limit");
}

Console.WriteLine("All checks passed.");

static void Check(bool condition, string scenario)
{
    if (!condition) throw new Exception(scenario);
}
