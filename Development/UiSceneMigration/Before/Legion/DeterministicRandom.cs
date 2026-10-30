namespace Legion
{
    /// <summary>Independent xorshift streams keep offers/Roll from changing spawns.</summary>
    public sealed class DeterministicRandom
    {
        public uint State { get; private set; }
        public DeterministicRandom(uint seed) { State = seed == 0 ? 0xA341316Cu : seed; }
        public uint NextUInt()
        {
            var x = State; x ^= x << 13; x ^= x >> 17; x ^= x << 5;
            return State = x;
        }
        public float Value() => (NextUInt() >> 8) * (1f / 16777216f);
        public int Range(int max) => max <= 0 ? 0 : (int)(NextUInt() % (uint)max);
    }
}
