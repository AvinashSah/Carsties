namespace AuctionService.Entities
{
    /// <summary>
    /// Lifecycle state of an auction. Stored as an integer, so existing values must not be renumbered.
    /// </summary>
    public enum AuctionStatus
    {
        Live = 0,
        Finished = 1,
        ReserveNotMet = 2
    }
}
