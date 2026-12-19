using static UnityEngine.Mathf;

namespace Unmath
{
	public struct Half4
	{
		public ushort x, y, z, w;

		public Half4(Float3 v)
		{
			x = FloatToHalf(v.x);
			y = FloatToHalf(v.y);
			z = FloatToHalf(v.z);
			w = FloatToHalf(0);
		}

		public Half4(Float4 v)
		{
			x = FloatToHalf(v.x);
			y = FloatToHalf(v.y);
			z = FloatToHalf(v.z);
			w = FloatToHalf(v.w);
		}

		public Half4(Float2 xy, float z, float w) : this(new Float4(xy, z, w)) { }
	}
}