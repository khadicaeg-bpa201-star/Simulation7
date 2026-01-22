using SimulationDay7.Utilities.Enums;

namespace SimulationDay7.Utilities.Extention
{
    public static class Validator
    {
        public static bool ValidateType(this IFormFile formFile,string type)
        {
            if (formFile.ContentType.Contains(type))
            {
                return true;
            }
            return false;
        }
        public static bool ValidateSize(this IFormFile formFile,FileSize fileSize,int size)
        {
            switch (fileSize)
            {
                case FileSize.Kb:
                    return formFile.Length > size * 1024;
                case FileSize.Mb:
                    return formFile.Length > size * 1024*1024;
                case FileSize.Gb:
                    return formFile.Length > size * 1024 * 1024*1024;
            }
            return false;
        }
        public async static Task<String> CreateFile(this IFormFile formFile,params string[] roots)
        {
            string fileName = String.Concat(Guid.NewGuid().ToString(), formFile.FileName);
            string path=String.Empty;
            for(int i=0; i<roots.Length; i++)
            {
                path=Path.Combine(path, roots[i]);
            }
            path=Path.Combine(path, fileName);
            using(FileStream fileStream=new(path, FileMode.Create))
            {
                formFile.CopyToAsync(fileStream);
            }
            return fileName;
        }
        public static void DeleteFile(this string fileName,params string[] roots)
        {
            string path = String.Empty;
            for (int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path, fileName);
            File.Delete(path);
        }
    }
}
