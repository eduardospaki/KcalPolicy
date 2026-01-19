using Microsoft.AspNetCore.Http;

namespace KcalPolicy.AI
{
    public static class KcalHelper
    {
        public static byte[] FileToByteArray(this IFormFile file)
        {
            if (file == null || file.Length == 0)
                return [];

            using (var ms = new MemoryStream())
            {
                file.CopyTo(ms);
                return ms.ToArray();
            }
        }
    }
}
