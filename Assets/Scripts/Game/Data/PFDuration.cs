
namespace PFGame.Data
{
    public enum DurationType : byte
    {
        EndOfTurn,
        Rounds,
        UntilRest,
        Indefinite,
    }

    public struct PFDuration
    {
        public DurationType DurationType;
        public byte NumOfType;
    }
}