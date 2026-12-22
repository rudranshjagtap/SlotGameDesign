using System.Collections.Generic;
using System.Linq;

namespace SlotMachine
{
    /// <summary>The win rule: every reel must show the same symbol on the payline.</summary>
    public static class PayoutCalculator
    {
        public static bool IsWin(IReadOnlyList<SymbolDefinition> payline)
        {
            return payline.Count > 0 && payline.All(symbol => symbol == payline[0]);
        }

        /// <summary>Credits won on this payline, or 0 when it is not a win.</summary>
        public static int Calculate(IReadOnlyList<SymbolDefinition> payline, int bet)
        {
            return IsWin(payline) ? bet * payline[0].PayoutMultiplier : 0;
        }
    }
}
