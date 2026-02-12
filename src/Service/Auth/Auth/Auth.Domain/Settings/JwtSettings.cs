using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Domain.Settings
{
    public class JwtSettings
    {
        public string Audience { get; set; }
        
        public string Issuer { get; set; }
        
        public string Secret { get; set; }
         
        public int TokenValidityInMinutes { get; set; }
       
        public int RefreshTokenValidityInDays { get; set; }
       
    }
}
