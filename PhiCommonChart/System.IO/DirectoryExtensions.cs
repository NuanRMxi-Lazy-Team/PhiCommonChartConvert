using System;
using System.IO;
using System.Linq;
// ReSharper disable CheckNamespace
namespace System.IO
{
    public static class DirectoryExtensions
    {
        /// <summary>
        /// 判断目录中是否包含指定扩展名的文件
        /// </summary>
        /// <param name="directoryPath">目录路径</param>
        /// <param name="extension">扩展名（必须包含点，如 .fs）</param>
        /// <param name="searchOption">是否包含子目录</param>
        /// <returns>是否存在该扩展名文件</returns>
        public static bool ContainsExtension(this DirectoryInfo directory, string extension, SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            if (directory == null || !directory.Exists)
                return false;

            return directory.EnumerateFiles("*", searchOption)
                .Any(f => string.Equals(f.Extension, extension, StringComparison.OrdinalIgnoreCase));
        }

        public static bool ContainsExtension(string directoryPath, string extension, SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
                return false;

            return new DirectoryInfo(directoryPath)
                .EnumerateFiles("*", searchOption)
                .Any(f => string.Equals(f.Extension, extension, StringComparison.OrdinalIgnoreCase));
        }
    }
}