namespace TGL.FileUtility.Data
{
	public class ReadFileData<T>
	{
		public T fileData;
		public bool isReadSuccessfully = false;
		public FireReadErrorCodes failureCode;
		public string failureMessage;
	}
}