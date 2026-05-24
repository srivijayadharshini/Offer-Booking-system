import Layout from "../components/Layout";
import OfferCard from "../components/OfferCard";

function Offers() {

  const offers = [
    {
      id: 1,
      title: "Summer Sale",
      description: "50% off hotel bookings",
      discount: 50,
    },
    {
      id: 2,
      title: "Travel Offer",
      description: "30% off holiday packages",
      discount: 30,
    },
    {
      id: 3,
      title: "Flight Deal",
      description: "25% off flights",
      discount: 25,
    },
  ];

  return (
    <Layout>

      <h1 className="title">Available Offers</h1>

      <p className="subtitle">
        Book your favorite offers now
      </p>

      <div className="grid">
        {offers.map((offer) => (
          <OfferCard
            key={offer.id}
            offer={offer}
          />
        ))}
      </div>

    </Layout>
  );
}

export default Offers;