using BacBo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BacBo.Strategies
{
    public interface IStrategy
    {
        string GetNome();
        void SetAnalysis(Analysis analysis);
        bool Bet();
        void NewCycle();
        void DestroyCycle();
        decimal GetBetAmount();
        Desk.Results GetChoice();
    }
}
