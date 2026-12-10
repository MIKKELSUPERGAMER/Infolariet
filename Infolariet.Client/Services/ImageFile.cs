using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace Infolariet.Client.Services
{
    // Billed-upload i admin: billedet gemmes direkte i de FilePath-felter der allerede findes
    // (QuestionFilePath, QuizFilePath osv., nvarchar(max) i databasen) som en "data:image/...;base64,..."-tekst.
    // Så ligger billederne i databasen sammen med alt det andet, og <img src="..."> på børneskærmen virker uden ændringer.
    // Billedet gøres mindre i browseren først, så det ikke fylder for meget i databasen og i API-svarene.
    public static class ImageFile
    {
        private const int MaxSide = 1000;                 // højst 1000 px bredt/højt
        private const long MaxBytes = 2 * 1024 * 1024;    // højst 2 MB efter formindskelse
        private const long SmallBytes = 300 * 1024;       // billeder under 300 KB bruges som de er

        // Giver billedet som data-URL, eller null hvis filen ikke er et billede eller er for stor
        public static async Task<string?> ToDataUrl(IBrowserFile file)
        {
            if (!file.ContentType.StartsWith("image/")) return null;

            string format = file.ContentType;
            try
            {
                IBrowserFile small = file;
                if (file.Size > SmallBytes)
                {
                    format = file.ContentType == "image/png" ? "image/png" : "image/jpeg"; // PNG beholder gennemsigtighed
                    small = await file.RequestImageFileAsync(format, MaxSide, MaxSide);
                }
                await using Stream stream = small.OpenReadStream(MaxBytes);
                using MemoryStream memory = new MemoryStream();
                await stream.CopyToAsync(memory);
                return $"data:{format};base64,{Convert.ToBase64String(memory.ToArray())}";
            }
            catch (IOException) { return null; }  // stadig over MaxBytes
            catch (JSException) { return null; }  // browseren kunne ikke læse billedet
        }

        public const string ErrorText = "Billedet kunne ikke bruges. Vælg et JPG- eller PNG-billede.";
    }
}
