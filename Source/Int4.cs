using System;

namespace Unmath
{
	[Serializable]
	public struct Int4
	{
		public int x, y, z, w;

		public Int4(int x, int y, int z, int w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		public Int3 yzw => new(y, z, w);

		public static implicit operator Int4(int a) => new(a, a, a, a);

		public static explicit operator Int4(Float4 a) => new((int)a.x, (int)a.y, (int)a.z, (int)a.w);

		public static Int4 operator -(Int4 a, Int4 b) => new(a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w);
		public static Int4 operator &(Int4 a, Int4 b) => new(a.x & b.x, a.y & b.y, a.z & b.z, a.w & b.w);
		public readonly Int4 ShiftL(Int4 b) => new(x << b.x, y << b.y, z << b.z, w << b.w);
	}
}