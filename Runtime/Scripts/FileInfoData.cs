using System;
using UnityEngine;

namespace TGL.FileUtility.Info
{
	[Serializable]
	public class FileInfoData
	{
		/// <summary>
		/// complete path(directory path from persistant data + file name + file extension) of the file being read or written
		/// </summary>
		public string completeFilePath;

		/// <summary>
		/// What was the file Data when we last updated the file content
		/// </summary>
		public string lastFileData;

		/// <summary>
		/// the file is currently being written, do not update the <see cref="lastFileData"/> while this is true
		/// </summary>
		public bool fileBeingWritten;

		/// <summary>
		/// when did we last try to save the file?
		/// </summary>
		public DateTime lastSaveTime;

		/// <summary>
		/// when did we last try to read the file?
		/// </summary>
		public DateTime lastReadTime;

		/// <summary>
		/// when did we last write the file?
		/// </summary>
		public DateTime lastFileWriteTime;

		/// <summary>
		/// if true, use async write, <br/>if false, use coroutine
		/// </summary>
		public bool useAsyncOperation;

		/// <summary>
		/// can we use chunks for files?<br/>
		/// for large size files, we use chunks for read and write <br/>
		/// for small size, using chunks wastes a lot of processing
		/// </summary>
		public bool isValidForChunks;

		/// <summary>
		/// if true, save this file info in project's runtime memory.
		/// </summary>
		public bool saveInRam;

		public void UpdateFileData(string fileData)
		{
			if (fileBeingWritten)
			{
				Debug.LogError($"Cannot update data in file, it is already being written");
				throw new Exception("Cannot update data in file, it is already being written");
			}

			lastFileData = fileData;
			lastSaveTime = DateTime.Now;
		}

		public string GetFileData()
		{
			lastReadTime = DateTime.Now;
			return lastFileData;
		}

		public FileInfoData(string path, bool usingAsyncOperation, bool saveInMemory, bool useChunks)
		{
			completeFilePath = path;
			useAsyncOperation = usingAsyncOperation;
			saveInRam = saveInMemory;
			isValidForChunks = useChunks;
		}

		public static readonly FileInfoData DefaultNull = new FileInfoData(string.Empty, false, false, false)
		{
			lastFileData = string.Empty,
			fileBeingWritten = false,
			lastSaveTime = DateTime.MinValue,
			lastReadTime = DateTime.MinValue,
			lastFileWriteTime = DateTime.MinValue,
		};

		public static FileInfoData DefaultAsync => new FileInfoData(string.Empty, true, false, false)
			{
				lastFileData = string.Empty,
				fileBeingWritten = false,
				lastSaveTime = DateTime.MinValue,
				lastReadTime = DateTime.MinValue,
				lastFileWriteTime = DateTime.MinValue,
			};
	}
}