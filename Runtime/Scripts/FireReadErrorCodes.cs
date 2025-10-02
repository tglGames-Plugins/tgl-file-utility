namespace TGL.FileUtility.Data
{
	public enum FireReadErrorCodes
	{
		None = 0,
		PathNotValid = 1,
		FileDoesNotExists = 2,
		FileContentIsEmpty = 3,
		WrongFileDatatype = 4,
		IOException = 5,
		UndefinedException = 6,
		TaskCancelled = 7,
	}
}