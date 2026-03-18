namespace JojiCouriers.Repositories
{
    class InMemoryOfferRepository : IOfferRepository
    {
        private readonly Dictionary<string, Offer> _offers = new(StringComparer.OrdinalIgnoreCase);
        private readonly object _lock = new();

        public Offer? GetByOfferCode(string offerCode)
        {
            lock (_lock)
            {
                return _offers.TryGetValue(offerCode, out var offer) ? offer : null;
            }
        }

        public IEnumerable<Offer> GetAll()
        {
            lock (_lock)
            {
                return _offers.Values.ToList();
            }
        }

        public void Add(Offer offer)
        {
            if (offer == null) throw new ArgumentNullException(nameof(offer));

            lock (_lock)
            {
                _offers[offer.OfferCode] = offer;
            }
        }

        public bool Exists(string offerCode)
        {
            lock (_lock)
            {
                return _offers.ContainsKey(offerCode);
            }
        }
    }
}
