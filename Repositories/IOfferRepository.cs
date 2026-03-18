namespace JojiCouriers.Repositories
{
    interface IOfferRepository
    {
        Offer? GetByOfferCode(string offerCode, CancellationToken cancellationToken = default);
        IEnumerable<Offer> GetAll(CancellationToken cancellationToken = default);
        void Add(Offer offer, CancellationToken cancellationToken = default);
        bool Exists(string offerCode, CancellationToken cancellationToken = default);
    }
}
