namespace GameZone.Attributes
{
	public class FileExtensionValidationAttribute : ValidationAttribute
	{
		private readonly string _allowedExtensions;
		public FileExtensionValidationAttribute(string allowedExtensions)
		{
			_allowedExtensions = allowedExtensions;
		}

		protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
		{
			if (value is IFormFile file)
			{
				var extension = Path.GetExtension(file.FileName).ToLower();
				var allowedExtensionsArray = _allowedExtensions.Split(',', StringSplitOptions.RemoveEmptyEntries)
															   .Select(ext => ext.Trim().ToLower())
															   .ToArray();
				if (!allowedExtensionsArray.Contains(extension))
				{
					return new ValidationResult($"Invalid file extension. Allowed extensions are: {_allowedExtensions}");
				}
			}
			return ValidationResult.Success;
		}
	}
}
