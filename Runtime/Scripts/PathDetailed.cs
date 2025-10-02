using System.IO;
namespace TGL.FileUtility.Data
{
    public class PathDetailed
    {
        /// <summary>
        /// parent directory path
        /// </summary>
        public readonly string directoryPath;
        /// <summary>
        /// name of the parent directory
        /// </summary>
        public readonly string directoryName;
        /// <summary>
        /// file name - extension
        /// </summary>
        public readonly string fileNameWithoutExt;
        /// <summary>
        /// file extension
        /// </summary>
        public readonly string extension;
        /// <summary>
        /// file name + extension
        /// </summary>
        public readonly string fileNameWithExt;
        /// <summary>
        /// completely directory path + file name + extension
        /// </summary>
        public readonly string fullPath;

        public PathDetailed(string relativeFilePathWithExt)
        {
            if(string.IsNullOrEmpty(relativeFilePathWithExt))
            {
                directoryPath = string.Empty;
                directoryName = string.Empty;
                fileNameWithoutExt = string.Empty;
                extension = string.Empty;
                fileNameWithExt = string.Empty;
                fullPath = string.Empty;
                return;
            }
            this.fullPath = relativeFilePathWithExt;
            this.fileNameWithExt = Path.GetFileName(relativeFilePathWithExt);
            this.fileNameWithoutExt = Path.GetFileNameWithoutExtension(relativeFilePathWithExt);
            this.extension = Path.GetExtension(relativeFilePathWithExt);
            this.directoryName = Path.GetDirectoryName(relativeFilePathWithExt);
            this.directoryPath = fullPath.Substring(0, fullPath.Length - fileNameWithExt.Length);
        }

        public virtual bool IsValid()
        {
            return !string.IsNullOrEmpty(directoryPath) && !string.IsNullOrEmpty(fileNameWithoutExt) && !string.IsNullOrEmpty(fileNameWithExt) && !string.IsNullOrEmpty(extension) && fileNameWithExt.Length != fileNameWithoutExt.Length;
        }
    }
}