namespace JojiCouriers.Repositories
{
    class InMemoryOfferRepository : IOfferRepository
    {
        private readonly Dictionary<string, Offer> _offers = new(StringComparer.OrdinalIgnoreCase);
        private readonly object _lock = new();

        public Offer? GetByOfferCode(string offerCode, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            lock (_lock)
            {
                return _offers.TryGetValue(offerCode, out var offer) ? offer : null;
            }
        }

        public IEnumerable<Offer> GetAll(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            lock (_lock)
            {
                return _offers.Values.ToList();
            }
        }

        public void Add(Offer offer, CancellationToken cancellationToken = default)
        {
            if (offer == null) throw new ArgumentNullException(nameof(offer));
            cancellationToken.ThrowIfCancellationRequested();

            lock (_lock)
            {
                _offers[offer.OfferCode] = offer;
            }
        }

        public bool Exists(string offerCode, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            lock (_lock)
            {
                return _offers.ContainsKey(offerCode);
            }
        }
    }
}
