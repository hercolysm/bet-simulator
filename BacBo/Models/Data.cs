using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BacBo.Models
{
    public class Data
    {
        public int Number
        {
            get; private set;
        }

        public void Play()
        {
            Random random = new Random();
            Number = random.Next(1, 6);
        }
    }
}
