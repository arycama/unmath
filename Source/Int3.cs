using System;

namespace Unmath
{
	[Serializable]
	public struct Int3 : IEquatable<Int3>
	{
		public int x, y, z;

		public readonly Int2 xy => new(x, y);
		public readonly Int2 xz => new(x, z);
		public readonly Int2 yz => new(y, z);

		public Int3(int x, int y, int z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		public Int3(Int2 xy, int z) : this(xy.x, xy.y, z) { }

		public static implicit operator Int3(int x) => new(x, x, x);
		public static explicit operator Float3(Int3 x) => new(x.x, x.y, x.z);

		public static bool operator ==(Int3 left, Int3 right) => left.x == right.x && left.y == right.y && left.z == right.z;
		public static bool operator !=(Int3 left, Int3 right) => left.x != right.x || left.y != right.y || left.z != right.z;

		public static Int3 operator +(Int3 a, Int3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);
		public static Int3 operator -(Int3 a, Int3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
		public static Int3 operator *(Int3 a, Int3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);
		public static Int3 operator /(Int3 a, Int3 b) => new(a.x / b.x, a.y / b.y, a.z / b.z);

		public readonly override string ToString() => $"({x}, {y}, {z})";

		public override readonly bool Equals(object obj) => obj is Int3 @int && Equals(@int);

		public readonly bool Equals(Int3 other) => x == other.x && y == other.y && z == other.z;

		public override readonly int GetHashCode() => HashCode.Combine(x, y, z);
	}
}