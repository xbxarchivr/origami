namespace origami.Helpers
{
    public class ClientTicket
    {
        public static string GenerateClientTicket(long userId, string username, string jobId)
        {
            DateTime currentUtcDateTime = DateTime.UtcNow;
            string dateTime = currentUtcDateTime.ToString("M/d/yyyy h:mm:ss tt");
            string ticket = $"{userId}\n{username}\n0\n{jobId}\n{dateTime}";
            string ticketSignature = Signing.SignString(ticket);
            string ticket2 = $"{userId}\n{jobId}\n{dateTime}";
            string ticket2Signature = Signing.SignString(ticket2);
            string finalTicket = $"{dateTime};{ticketSignature};{ticket2Signature};3";
            return finalTicket;
        }
    }
}
