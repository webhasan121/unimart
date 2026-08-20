using System.ComponentModel.DataAnnotations;

namespace Unimart.ViewModels.Frontend;

public class DeliveryDetailsViewModel
{
    [Required(ErrorMessage = "First name is required."), StringLength(60, MinimumLength = 2, ErrorMessage = "First name must be 2-60 characters."), RegularExpression(@"^[\p{L} .'-]+$", ErrorMessage = "Enter a valid first name.")] public string FirstName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Last name is required."), StringLength(60, MinimumLength = 2, ErrorMessage = "Last name must be 2-60 characters."), RegularExpression(@"^[\p{L} .'-]+$", ErrorMessage = "Enter a valid last name.")] public string LastName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Email is required."), EmailAddress(ErrorMessage = "Enter a valid email address."), StringLength(255)] public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Mobile number is required."), RegularExpression(@"^\+?[0-9 ()-]{7,20}$", ErrorMessage = "Enter a valid mobile number.")] public string Phone { get; set; } = string.Empty;
    [Required(ErrorMessage = "City is required."), StringLength(100, MinimumLength = 2), RegularExpression(@"^[\p{L} .'-]+$", ErrorMessage = "Enter a valid city.")] public string City { get; set; } = string.Empty;
    [Required(ErrorMessage = "Postcode is required."), StringLength(20, MinimumLength = 3), RegularExpression(@"^[A-Za-z0-9 -]+$", ErrorMessage = "Enter a valid postcode.")] public string Postcode { get; set; } = string.Empty;
    [Required(ErrorMessage = "Address is required."), StringLength(500, MinimumLength = 5, ErrorMessage = "Address must be 5-500 characters.")] public string Address { get; set; } = string.Empty;
}
