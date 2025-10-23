using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProject
{
    internal class UserValidationManager : IUserValidationService
    {
        public bool Validate(Gamer gamer)
        {
            if (gamer.IdentityNumber == 123456789 && gamer.BirthYear == 2004 && gamer.FirstName == "Yusuf" && gamer.LastName == "Karaca")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
    }
}
