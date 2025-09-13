namespace BankService.DTOs
{
    public class GetBanksApiResponse
    {
        public List<BankItem> Result { get; set; } = new(); 
        public string ErrorMessage { get; set; } = string.Empty;
        public List<string> ErrorMessages { get; set; } = new();
        public bool HasError { get; set; }
        public DateTime TimeGenerated { get; set; }
    }
}
