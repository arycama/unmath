using static Unmath.Math;

namespace Unmath
{
	public static class Packing
	{
		public static int Exp2Pow2(int x) => 1 << x;

		public static int Quantize(float x, int bits) => (int)(x * (Exp2Pow2(bits) - 1) + 0.5f);
		public static Float4 Quantize(Float4 x, Int4 bits) => x * (new Int4(1 << bits.x, 1 << bits.y, 1 << bits.z, 1 << bits.w) - 1) + 0.5f;

		public static int BitOr(Int2 x) { return x.x | x.y; }
		public static int BitOr(Int3 x) { return x.x | BitOr(x.yz); }
		public static int BitOr(Int4 x) { return x.x | BitOr(x.yzw); }

		public static int BitPack(int data, int size, int offset) => (data & (Exp2Pow2(size) - 1)) << offset;
		public static Int4 BitPack(Int4 data, Int4 size, Int4 offset) => (data & (new Int4(1 << size.x, 1 << size.y, 1 << size.z, 1 << size.w) - 1)).ShiftL(offset);

		public static int BitPackFloat(float data, int size, int offset) => BitPack(Quantize(data, size), size, offset);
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

		public static uint PackUNorm1010102(uint r10, uint g10, uint b10, uint a2)
		{
			return (r10 & 0x3FFu) | ((g10 & 0x3FFu) << 10) | ((b10 & 0x3FFu) << 20) | ((a2 & 0x3u) << 30);
		}

		public static Float3 FromToRotationZ(Float3 t, Float3 u)
		{
			t.z += 1.0f;
			u.xy = -u.xy;
			return t.Dot(u) * Rcp(t.z) * t - u;
		}

		public static Float3 FromToRotationZInverse(Float3 n, Float3 t)
		{
			n = new Float3(-n.xy, n.z);
			return FromToRotationZ(n, t);
		}

		public static float EncodeDiamond(Float2 p)
		{
			var x = p.x * Rcp(Abs(p.x) + Abs(p.y));
			var pySign = p.y < 0.0f ? -1.0f : 1.0f;
			return -pySign * 0.25f * x + 0.5f + pySign * 0.25f;
		}

		public static uint PackPyramidDiamondFrame(Float3 normal, Float4 tangent)
		{
			// Extract normal sign and flip normal+tangent.z into upper hemisphere
			var normalFlip = normal.z < 0.0f;
			var hemisphereNormal = new Float3(normal.xy, Abs(normal.z));
			var hemisphereTangent = new Float3(tangent.xy, Flip(tangent.z, normalFlip));

			// Encode and quantize hemisphere normal
			var pyramidUv = NormalToPyramidUv(hemisphereNormal);
			var qX = Quantize(pyramidUv.x, 10);
			var qY = Quantize(pyramidUv.y, 10);

			// Reconstruct the quantized normal and reorthogonalize tangent
			var pyramidUvQuantized = new Float2(qX / 1023.0f, qY / 1023.0f);
			var unpackedNormal = PyramidUvToNormal(pyramidUvQuantized);
			hemisphereTangent -= unpackedNormal * hemisphereTangent.Dot(unpackedNormal);

			// Rotate tangent back into the 2D XY plane and diamond-encode to 10 bits
			var localTangent = FromToRotationZInverse(unpackedNormal, hemisphereTangent).xy;
			var diamondAngle = EncodeDiamond(localTangent);
			var diamondAngleQuantized = Quantize(diamondAngle, 10);

			// Pack normal hemisphere and bitangent sign into last 2 bits, slightly rearranged for faster decoding
			var bitangentFlipBit = tangent.w < 0.0f ? 1u : 0u;
			var normalFlipBit = normalFlip ? 1u : 0u;
			var alpha2 = (normalFlipBit << 1) | (normalFlipBit ^ bitangentFlipBit);

			return PackUNorm1010102((uint)qX, (uint)qY, (uint)diamondAngleQuantized, alpha2);
		}

		public static Float2 NormalToOctahedralUv(Float3 n)
		{
			n *= Rcp(n.Abs.Dot(1.0f));
			var t = Saturate(-n.z);

			Float2 result;
			result.x = n.x + (n.x >= 0.0f ? t : -t);
			result.y = n.y + (n.y >= 0.0f ? t : -t);
			return result;
		}

		public static short FloatToSNorm(float x)
		{
			var c = x * 32767.0f;
			c += c >= 0.0f ? 0.5f : -0.5f;
			return (short)c;
		}
	}
}