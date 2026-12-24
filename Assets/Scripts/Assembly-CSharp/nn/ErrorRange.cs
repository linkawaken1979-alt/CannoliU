namespace nn
{
	public class ErrorRange
	{
		private int _module;

		private int _descriptionBegin;

		private int _descriptionEnd;

		public int Module
		{
			get
			{
				return _module;
			}
		}

		public int DescriptionBegin
		{
			get
			{
				return _descriptionBegin;
			}
		}

		public int DescriptionEnd
		{
			get
			{
				return _descriptionEnd;
			}
		}

		internal ErrorRange(int Module, int DescriptionBegin, int DescriptionEnd)
		{
			_module = Module;
			_descriptionBegin = DescriptionBegin;
			_descriptionEnd = DescriptionEnd;
		}

		public bool Includes(Result result)
		{
			if (result.GetModule() != Module)
			{
				return false;
			}
			int description = result.GetDescription();
			return DescriptionBegin <= description && description < DescriptionEnd;
		}
	}
}
