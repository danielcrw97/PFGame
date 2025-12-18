
namespace PFGame.Data
{
    public enum DurationType : byte
    {
        EndOfTurn,
        Rounds,
        EncounterEnd,
        Hour,
        UntilRest,
        Indefinite,
    }

    public struct PFDuration
    {
        public DurationType DurationType;
        public byte NumOfType;
    }
}