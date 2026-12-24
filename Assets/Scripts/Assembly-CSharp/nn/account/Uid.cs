namespace nn.account
{
	public struct Uid
	{
		public static readonly Uid Invalid = default(Uid);

		public ulong _data0;

		public ulong _data1;

		public bool IsValid()
		{
			return _data0 != 0 || _data1 != 0;
		}

		public override string ToString()
		{
			return string.Format("{0,0:X16}{1,0:X16}", _data0, _data1);
		}

		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public static bool operator ==(Uid lhs, Uid rhs)
		{
			return Nn.OperatorEquals(lhs, rhs);
		}

		public static bool operator !=(Uid lhs, Uid rhs)
		{
			return !(lhs == rhs);
		}
	}
}
