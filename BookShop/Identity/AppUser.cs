using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin.BuilderProperties;

namespace BookShop.Identity
{
    public class AppUser: IdentityUser
    {
        public string FullName { get; set; }
        public string Address { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}