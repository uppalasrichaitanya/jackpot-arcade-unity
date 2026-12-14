using System;

namespace Jackpot
{
    public sealed class SlotRules
    {
        public const int ReelCount = 3;
        public const int SymbolCount = 4;
        public const int StartingCredits = 500;

        private static readonly int[] Bets = { 10, 50, 100 };
        private static readonly int[] Multipliers = { 24, 8, 12, 16 };

        public static int GetBet(int index) => Bets[index];
        public static int GetMultiplier(int symbol) => Multipliers[symbol];

        public static int Payout(int[] symbols, int bet)
        {
            if (symbols[0] != symbols[1] || symbols[0] != symbols[2])
                return 0;

            return GetMultiplier(symbols[0]) * bet;
        }
    }

    public sealed class SlotSession
    {
        private readonly Random random;
        private Spin pendingSpin;

        public SlotSession(Random random)
        {
            this.random = random;
        }

        public long Credits { get; private set; } = SlotRules.StartingCredits;
        public int LastWin { get; private set; }
        public bool IsSpinning => pendingSpin != null;

        public Spin StartSpin(int betIndex)
        {
            int bet = SlotRules.GetBet(betIndex);
            if (IsSpinning || Credits < bet)
                return null;

            var symbols = new int[SlotRules.ReelCount];
            for (int reel = 0; reel < symbols.Length; reel++)
                symbols[reel] = random.Next(SlotRules.SymbolCount);

            Credits -= bet;
            LastWin = 0;
            pendingSpin = new Spin(symbols, SlotRules.Payout(symbols, bet));
            return pendingSpin;
        }

        public int Settle(Spin spin)
        {
            if (spin == null || pendingSpin != spin)
                return 0;

            pendingSpin = null;
            LastWin = spin.Payout;
            Credits += LastWin;
            return LastWin;
        }

        public bool Reset()
        {
            if (IsSpinning)
                return false;

            Credits = SlotRules.StartingCredits;
            LastWin = 0;
            return true;
        }
    }

    public sealed class Spin
    {
        private readonly int[] symbols;

        internal Spin(int[] symbols, int payout)
        {
            this.symbols = symbols;
            Payout = payout;
        }

        public int Payout { get; }
        public int GetSymbol(int reel) => symbols[reel];
    }
}
