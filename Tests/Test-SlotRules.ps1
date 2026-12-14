$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$rules = Get-Content -Raw -LiteralPath (Join-Path $project 'Assets/Scripts/SlotRules.cs')
$rules += @'

namespace Jackpot
{
    public static class SlotRulesChecks
    {
        private sealed class ReelSequence : Random
        {
            private readonly int[] symbols;
            private int next;

            public ReelSequence(params int[] symbols) { this.symbols = symbols; }

            public override int Next(int maxValue)
            {
                Require(maxValue == SlotRules.SymbolCount, "Each roll must cover all symbols.");
                return symbols[next++ % symbols.Length];
            }
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }

        public static string Run()
        {
            int[] expectedMultipliers = { 24, 8, 12, 16 };
            int[] expectedBets = { 10, 50, 100 };
            int outcomes = 0;
            for (int betIndex = 0; betIndex < expectedBets.Length; betIndex++)
            {
                int bet = expectedBets[betIndex];
                Require(SlotRules.GetBet(betIndex) == bet, "Incorrect bet.");
                for (int first = 0; first < 4; first++)
                for (int second = 0; second < 4; second++)
                for (int third = 0; third < 4; third++)
                {
                    int expected = first == second && second == third ? bet * expectedMultipliers[first] : 0;
                    var session = new SlotSession(new ReelSequence(first, second, third));
                    var spin = session.StartSpin(betIndex);
                    Require(spin.GetSymbol(0) == first && spin.GetSymbol(1) == second
                        && spin.GetSymbol(2) == third, "The spin changed an RNG result.");
                    Require(session.Credits == 500 - bet && session.IsSpinning, "Bet was not debited once.");
                    Require(session.StartSpin(betIndex) == null, "A second spin was allowed.");
                    Require(!session.Reset(), "A reset interrupted a spin.");
                    Require(session.Settle(spin) == expected, "Incorrect payout for " + first + second + third);
                    Require(session.Credits == 500 - bet + expected && session.LastWin == expected,
                        "Incorrect balance after settlement.");
                    Require(session.Settle(spin) == 0 && session.Credits == 500 - bet + expected,
                        "Spin paid twice.");
                    outcomes++;
                }
            }

            var exhausted = new SlotSession(new ReelSequence(0, 1, 2));
            for (int spin = 0; spin < 5; spin++)
                exhausted.Settle(exhausted.StartSpin(2));
            Require(exhausted.Credits == 0 && exhausted.StartSpin(0) == null, "Insufficient bet accepted.");
            Require(exhausted.Reset() && exhausted.Credits == 500 && exhausted.LastWin == 0, "Reset was incorrect.");
            return outcomes + " outcome/bet checks passed, plus insufficient-credits and reset checks.";
        }
    }
}
'@

Add-Type -TypeDefinition $rules
[Jackpot.SlotRulesChecks]::Run()
