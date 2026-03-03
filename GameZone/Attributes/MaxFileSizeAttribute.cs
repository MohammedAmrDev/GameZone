namespace GameZone.Attributes
{
	public class MaxFileSizeAttribute : ValidationAttribute
	{
		private readonly int _maxFileSizeInBytes;
		public MaxFileSizeAttribute(int maxFileSizeInBytes)
		{
			_maxFileSizeInBytes = maxFileSizeInBytes;
		}

		protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
		{
			if (value is IFormFile file)
			{
				if (file.Length > _maxFileSizeInBytes)
				{
					return new ValidationResult($"File size exceeds the maximum allowed size of {_maxFileSizeInBytes / (1024 * 1024)} MB.");
				}
			}
			return ValidationResult.Success;
		}
	}
}
