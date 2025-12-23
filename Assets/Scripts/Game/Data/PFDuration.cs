
namespace PFGame.Data
{
    public enum DurationType : byte
    {
        EndOfTurn,
        RoundStart,
        RoundEnd,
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