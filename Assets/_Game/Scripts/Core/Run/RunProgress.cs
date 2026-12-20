namespace LastLantern.Core.Run
{
    /// <summary>Hangi turda ne olduğunu ve seferin ne zaman bittiğini söyler. Saf C#.</summary>
    public sealed class RunProgress
    {
        private readonly RunConfig _config;

        public int Turn { get; private set; }
        public bool Finished { get; private set; }

        public RunProgress(RunConfig config)
        {
            _config = config;
            Turn = 1;
        }

        public bool IsCampTurn => Turn == _config.campTurn;
        public bool IsBossTurn => Turn == _config.bossTurn;
        public bool HasOffer => !IsCampTurn && !IsBossTurn;

        /// <summary>Tur bitti; sıradakine geç.</summary>
        /// <returns>Sefer sona erdiyse (son tur da bitti) true.</returns>
        public bool CompleteTurn()
        {
            if (Finished) return true;
            if (Turn >= _config.turnCount)
            {
                Finished = true;
                return true;
            }
            Turn++;
            return false;
        }

        public void Fail()
        {
            Finished = true;
        }
    }
}
