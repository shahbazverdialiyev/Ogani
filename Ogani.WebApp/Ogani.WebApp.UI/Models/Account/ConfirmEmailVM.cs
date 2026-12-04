using System.ComponentModel.DataAnnotations;

namespace Ogani.WebApp.UI.Models.Account
{
    public record ConfirmEmailVM(string userId, string token)
    {
        [Required(ErrorMessage = "Invalid confirm")]
        public string userId { get; set; } = userId;

        [Required(ErrorMessage = "Invalid confirm")]
        public string token { get; set; } = token;
    }
}
