namespace origami.Models
{
    public class SignupRequest
    {
        public string username { get; set; }
        public string password { get; set; }
        public string birthday { get; set; }
        public int gender { get; set; }
        public bool isTosAgreementBoxChecked { get; set; }
        public string context { get; set; }
    }
}
