using static UnityEngine.Mathf;

namespace Unmath
{
	public struct Half2
	{
		public ushort x, y;

		public Half2(Float2 v)
		{
			x = FloatToHalf(v.x);
			y = FloatToHalf(v.y);
		}
	}
}