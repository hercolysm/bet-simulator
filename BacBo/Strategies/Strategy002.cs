using BacBo.Models;
using System.Runtime.CompilerServices;

namespace BacBo.Strategies
{
    public class Strategy002 : Strategy
    {
        /*
            Fator: 1x
            ciclo 1: 2.5 x 1 = 2.5
            ciclo 2: -
            ciclo 3: 2.5 x 1 = 2.5
            ciclo 4: -
            ciclo 5: 2.5 x 1 = 2.5
        */
        
        private bool _makeBet;

        public Strategy002()
        {
            Name = "Cor sim, Cornão";
            BetAmount = Convert.ToDecimal(2.5);
            _makeBet = false;
        }

        public override bool Bet()
        {
            if (_makeBet)
            {
                _makeBet = false;
            }
            else
            {
                _makeBet = true;
            }

            return _makeBet;
        }

        public override void NewCycle()
        {
            
        }

        public override void DestroyCycle()
        {
            
        }

        public override Desk.Results GetChoice()
        {
            Desk Desk = new Desk();
            return Desk.Results.Tie;
        }
    }
}
