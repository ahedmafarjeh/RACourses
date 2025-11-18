using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Utils
{
    public interface ISeedData
    {
        Task IdentityDataSeedingAsync();

    }
}
