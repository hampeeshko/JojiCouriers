using JojiCouriers.Repositories;

namespace JojiCouriers.Data
{
    static class OfferSeeder
    {
        public static void SeedOffers(IOfferRepository repository)
        {
            // OFR001: min_distance=0, max_distance=200, min_weight=70, max_weight=200
            repository.Add(new Offer(
                id: "1",
                offerCode: "OFR001",
                type: OfferType.Percent,
                value: 10,
                minWeight: 70,
                maxWeight: 200,
                minDistance: 0,
                maxDistance: 200,
                isValid: true
            ));

            // OFR002: min_distance=50, max_distance=150, min_weight=100, max_weight=250
            repository.Add(new Offer(
                id: "2",
                offerCode: "OFR002",
                type: OfferType.Percent,
                value: 10,
                minWeight: 100,
                maxWeight: 250,
                minDistance: 50,
                maxDistance: 150,
                isValid: true
            ));

            // OFR003: min_distance=50, max_distance=250, min_weight=10, max_weight=150
            repository.Add(new Offer(
                id: "3",
                offerCode: "OFR003",
                type: OfferType.Percent,
                value: 10,
                minWeight: 10,
                maxWeight: 150,
                minDistance: 50,
                maxDistance: 250,
                isValid: true
            ));
        }
    }
}
