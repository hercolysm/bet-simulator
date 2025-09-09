using BacBo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BacBo.Strategies
{
    public class Strategy003 : Strategy
    {
        /*
            Fator: 1x
            ciclo 1: 2.5 x 1 = 2.5 - player
            ciclo 2: 2.5 x 1 = 2.5 - banker
            ciclo 3: 2.5 x 1 = 2.5 - player
            ciclo 4: 2.5 x 1 = 2.5 - banker
            ciclo 5: 2.5 x 1 = 2.5 - player 
        */

        public Strategy003() 
        {
            Name = "Troca Troca";
            BetAmount = Convert.ToDecimal(2.5);
        }

        public override bool Bet()
        {
            return true;
        }

        public override void DestroyCycle()
        {
            
        }

        public override Desk.Results GetChoice()
        {
            Desk Desk = new Desk();

            if (_lastChoice.Equals(Desk.Results.PlayerWin))
            {
                _lastChoice =  Desk.Results.BankerWin;
            }
            else
            {
                _lastChoice = Desk.Results.PlayerWin;
            }

            return (Desk.Results)_lastChoice; 
        }

        public override void NewCycle()
        {
            
        }
    }
}
