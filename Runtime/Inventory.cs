using System;
using System.Collections.Generic;

namespace Avinir.Inventory
{
    public sealed class Inventory
    {
        public readonly struct Slot
        {
            public string Id { get; }
            public int Count { get; }
            internal Slot(string id, int count) { Id = id; Count = count; }
        }

        private readonly Slot[] slots;
        private readonly Dictionary<string, int> limits;
        public int Capacity => slots.Length;
        public Slot this[int index] => slots[index];

        public Inventory(int capacity, IDictionary<string, int> catalog)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            slots = new Slot[capacity];
            limits = new Dictionary<string, int>(catalog, StringComparer.Ordinal);
            foreach (var pair in limits)
                if (string.IsNullOrWhiteSpace(pair.Key) || pair.Value < 1)
                    throw new ArgumentException("Invalid item definition", nameof(catalog));
        }

        public long Count(string id)
        {
            long total = 0;
            foreach (var slot in slots)
                if (slot.Id == id) total += slot.Count;
            return total;
        }

        public bool TryAdd(string id, int amount)
        {
            if (amount < 1 || id == null || !limits.TryGetValue(id, out int limit)) return false;
            long room = 0;
            foreach (var slot in slots)
                if (slot.Count == 0 || slot.Id == id) room += limit - slot.Count;
            if (room < amount) return false;

            // Fill partial stacks before claiming new slots, even after a removal.
            for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < slots.Length && amount > 0; i++)
            {
                var s = slots[i];
                if (pass == 0 ? s.Id != id : s.Count != 0) continue;
                int take = Math.Min(amount, limit - s.Count);
                slots[i] = new Slot(id, s.Count + take);
                amount -= take;
            }
            return true;
        }

        public bool TryRemove(string id, int amount)
        {
            if (amount < 1 || Count(id) < amount) return false;
            for (int i = slots.Length - 1; i >= 0 && amount > 0; i--)
            {
                var s = slots[i];
                if (s.Id != id) continue;
                int take = Math.Min(s.Count, amount);
                slots[i] = take == s.Count ? default : new Slot(id, s.Count - take);
                amount -= take;
            }
            return true;
        }

        public bool TransferTo(Inventory target, string id, int amount)
        {
            if (target == null || target == this || amount < 1 || Count(id) < amount) return false;
            if (!target.TryAdd(id, amount)) return false;
            return TryRemove(id, amount);
        }
    }
}
