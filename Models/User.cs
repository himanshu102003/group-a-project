namespace AssetFlow.Auth.Models;

public class User
{
    public int user_id { get; set; }
    public string email { get; set; }
    public string name { get; set; }
    public string role { get; set; }  // Admin or Technician
    public string azure_ad_id { get; set; }  // oid from Azure AD
}
