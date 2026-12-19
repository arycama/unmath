using System;
using UnityEngine;
using static Unmath.Math;

namespace Unmath
{
	[Serializable]
	public struct Float4
	{
		public float x, y, z, w;

		public Float4(float x, float y, float z, float w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		public Float4(Float2 xy, Float2 zw) : this(xy.x, xy.y, zw.x, zw.y) { }
		public Float4(Float3 xyz, float w) : this(xyz.x, xyz.y, xyz.z, w) { }
		public Float4(Float2 xy, float z, float w) : this(xy.x, xy.y, z, w) { }

		public Float2 xy { readonly get => new(x, y); set { (x, y) = value; } }
		public Float3 xyz { readonly get => new(x, y, z); set { (x, y, z) = value; } }

		public readonly Float3 yzw => new(y, z, w);
		public readonly Float4 wwww => new(w, w, w, w);
		public readonly Float4 yzxw => new(y, z, x, w);

		public static Float4 Zero => new(0, 0, 0, 0);
		public static Float4 One => new(1, 1, 1, 1);
		public readonly Float4 PerspectiveDivide => new(xyz * Rcp(w), w);

		public static Float4 operator +(Float4 a, Float4 b) => new(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
		public static Float4 operator -(Float4 a, Float4 b) => new(a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w);
		public static Float4 operator *(float a, Float4 b) => new(a * b.x, a * b.y, a * b.z, a * b.w);
		public static Float4 operator *(Float4 a, float b) => new(a.x * b, a.y * b, a.z * b, a.w * b);
		public static Float4 operator *(Float4 a, Float4 b) => new(a.x * b.x, a.y * b.y, a.z * b.z, a.w * b.w);
		public static Float4 operator /(Float4 a, Float4 b) => new(a.x / b.x, a.y / b.y, a.z / b.z, a.w / b.w);

		public static explicit operator Float3(Float4 a) => new(a.x, a.y, a.z);

		public static implicit operator Float4(float a) => new(a, a, a, a);
		public static implicit operator Float4(Float2 a) => new(a.x, a.y, 0f, 0f);
		public static implicit operator Float4(Float3 a) => new(a.x, a.y, a.z, 0f);

		public static implicit operator Float4(Int2 a) => new(a.x, a.y, 0f, 0f);
		public static implicit operator Float4(Int3 a) => new(a.x, a.y, a.z, 0f);
		public static implicit operator Float4(Int4 a) => new(a.x, a.y, a.z, a.w);

		public static implicit operator Float4(Vector4 a) => new(a.x, a.y, a.z, a.w);

		public static implicit operator Vector4(Float4 a) => new(a.x, a.y, a.z, a.w);
		public static implicit operator Plane(Float4 a) => new(a.xyz, a.w);

		public static implicit operator Quaternion(Float4 a) => new(a.x, a.y, a.z, a.w);

		public override string ToString() => $"({x}, {y}, {z}, {w})";

		public static float Csum(Float4 a) => (a.x + a.y) + (a.z + a.w);
		public readonly void Deconstruct(out float x, out float y, out float z, out float w) { x = this.x; y = this.y; z = this.z; w = this.w; }
	}
}