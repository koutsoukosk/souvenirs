namespace Souvenirs.Models
{
    public class Souvenir
    {
        public int Id { get; set; } 
        public string SouvenirName { get; set; }=string.Empty;  
        public string CountryOfOrigin { get; set; } = string.Empty;
        public decimal? Value { get; set; }
        public int Quantity { get; set; }
        public string FriendID { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
    }
}
