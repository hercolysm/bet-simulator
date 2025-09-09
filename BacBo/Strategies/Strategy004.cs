using BacBo.Models;

namespace BacBo.Strategies
{
    public class Strategy004 : Strategy
    {
        /*
            Fator: 2x
            ciclo 1: 2.5 x 1 = 2.5
            ciclo 2: 2.5 x 2 = 5
            ciclo 3: 2.5 x 4 = 10
            ciclo 4: 2.5 x 8 = 20 
            ciclo 5: 2.5 x 16 = 40 (max)
        */
        
        public Strategy004()
        {
            Name = "Martin Gay M5 Consecutive";
            RestartStrategy();
        }

        public override bool Bet()
        {
            if (!IsConsecutive())
                return false;

            if (Cycle == 0)
                return true;

            return Cycle < MaxBetByCycle;
        }

        private bool IsConsecutive()
        {
            Desk Desk = new Desk();

            if (_analysis.LastResult.Equals(Desk.Results.PlayerWin))
            {
                if (_analysis.ConsecutivePlayerWin >= ConsecutivePlayer)
                {
                    return true;
                }
            }
            else if (_analysis.LastResult.Equals(Desk.Results.BankerWin))
            {
                if (_analysis.ConsecutiveBankerWin >= ConsecutiveBanker)
                {
                    return true;
                }
            }

            return false;
        }

        public override void NewCycle()
        {
            Cycle++; 
        }

        public override void DestroyCycle()
        {
            RestartStrategy();
            _lastChoice = null;
        }

        public override Desk.Results GetChoice()
        {
            if (_lastChoice != null)
                return (Desk.Results)_lastChoice;

            Desk Desk = new Desk();

            if (_analysis.LastResult.Equals(Desk.Results.PlayerWin))
            {
                return Desk.Results.PlayerWin;
            }
            
            return Desk.Results.BankerWin;
        }

        public override decimal GetBetAmount()
        {
            return BetAmount * GetMulplier();
        }

        private void RestartStrategy()
        {
            BetAmount = Convert.ToDecimal(2.5);
            MaxBetByCycle = 5;
            Fator = 2;
            Cycle = 0;
            Multiplier = 1;
            ConsecutivePlayer = 2;
            ConsecutiveBanker = 2;
        }

        private int GetMulplier()
        {
            if (Cycle > 1)
                Multiplier = Multiplier * Fator;

            return Multiplier;
        }
    }
}