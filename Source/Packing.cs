using static Unmath.Math;

namespace Unmath
{
	public static class Packing
	{
		public static int Exp2Pow2(int x) => 1 << x;

		public static float Quantize(float x, int bits) => x * (Exp2Pow2(bits) - 1) + 0.5f;
		public static Float4 Quantize(Float4 x, Int4 bits) => x * (new Int4(1 << bits.x, 1 << bits.y, 1 << bits.z, 1 << bits.w) - 1) + 0.5f;

		public static int BitOr(Int2 x) { return x.x | x.y; }
		public static int BitOr(Int3 x) { return x.x | BitOr(x.yz); }
		public static int BitOr(Int4 x) { return x.x | BitOr(x.yzw); }

		public static int BitPack(int data, int size, int offset) => (data & (Exp2Pow2(size) - 1)) << offset;
		public static Int4 BitPack(Int4 data, Int4 size, Int4 offset) => (data & (new Int4(1 << size.x, 1 << size.y, 1 << size.z, 1 << size.w) - 1)).ShiftL(offset);

		public static int BitPackFloat(float data, int size, int offset) => BitPack((int)Quantize(data, size), size, offset);
		public static int BitPackFloat(Float4 data, Int4 size, Int4 offset) => BitOr(BitPack((Int4)Quantize(data, size), size, offset));

		public static Float2 NormalToPyramidUv(Float3 n)
		{
			return Rcp(n.xy.Abs.MaxComponent + n.z) * n.xy * 0.5f + 0.5f;
		}

		public static Float3 PyramidUvToNormal(Float2 uv)
		{
			uv = uv * 2.0f - 1.0f;
			return new Float3(uv, 1.0f - uv.Abs.MaxComponent).Normalized;
		}

		public static int Float4ToR10G10B10A2Unorm(Float4 input)
		{
			return BitPackFloat(input, new Int4(10, 10, 10, 2), new Int4(0, 10, 20, 30));
		}
	}
}