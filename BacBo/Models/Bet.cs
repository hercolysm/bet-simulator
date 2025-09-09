using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BacBo.Models
{
    public class Bet
    {
        public Desk.Results Choice { get; private set; }
        public decimal Value { get; private set; }

        public Bet(Desk.Results Choice, decimal Value) 
        { 
            this.Choice = Choice;
            this.Value = Value;
        }
    }
}
