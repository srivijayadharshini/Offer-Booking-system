function OfferCard({ offer }) {
  return (
    <div className="card">

      <h2>{offer.title}</h2>

      <p style={{ margin: "15px 0" }}>
        {offer.description}
      </p>

      <h3 style={{ color: "#10b981" }}>
        {offer.discount}% OFF
      </h3>

      <button
        className="btn btn-primary"
        style={{ marginTop: "20px" }}
      >
        Book Now
      </button>

    </div>
  );
}

export default OfferCard;