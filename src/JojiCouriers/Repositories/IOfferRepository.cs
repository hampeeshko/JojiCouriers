namespace JojiCouriers.Repositories
{
    interface IOfferRepository
    {
        Offer? GetByOfferCode(string offerCode);
        IEnumerable<Offer> GetAll();
        void Add(Offer offer);
        bool Exists(string offerCode);
    }
}
