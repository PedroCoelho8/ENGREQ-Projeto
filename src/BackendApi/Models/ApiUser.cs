namespace BackendAPI.Models
{
   public class ApiUser
   {
      public int Id { get; set; }
      public string Username { get; set; }
      public string Password { get; set; } // Hash a senha ao salvar
   }
}