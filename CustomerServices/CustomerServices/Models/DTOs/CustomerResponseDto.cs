namespace CustomerServices.Models.DTOs
{
    public class CustomerResponseDto
    {
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string State { get; set; }
        public string Lga { get; set; }
        public bool IsPhoneVerified { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}