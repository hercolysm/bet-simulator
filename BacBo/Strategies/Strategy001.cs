using BacBo.Models;

namespace BacBo.Strategies
{
    public class Strategy001 : Strategy
    {
        /*
            Fator: 2x
            ciclo 1: 2.5 x 1 = 2.5
            ciclo 2: 2.5 x 2 = 5
            ciclo 3: 2.5 x 4 = 10
            ciclo 4: 2.5 x 8 = 20 
            ciclo 5: 2.5 x 16 = 40 (max)
        */
        
        public Strategy001()
        {
            Name = "Martin Gay M5";
            RestartStrategy();
        }

        public override bool Bet()
        {
            if (Cycle == 0)
                return true;

            return Cycle < MaxBetByCycle;
        }

        public override void NewCycle()
        {
            Cycle++; 
        }

        public override void DestroyCycle()
        {
            RestartStrategy();
        }

        public override Desk.Results GetChoice()
        {
            Desk Desk = new Desk();
            return Desk.Results.PlayerWin;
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