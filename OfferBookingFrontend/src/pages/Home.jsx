import { Link } from "react-router-dom";
import Layout from "../components/Layout";

function Home() {
  return (
    <Layout>

      <div className="hero">

        <h1>Offer Booking System</h1>

        <p>
          Discover amazing offers, book instantly,
          and manage everything in one place.
        </p>

        <div
          style={{
            display: "flex",
            justifyContent: "center",
            gap: "15px",
          }}
        >
          <Link to="/offers">
            <button className="btn btn-primary">
              Explore Offers
            </button>
          </Link>

          <Link to="/bookings">
            <button className="btn btn-success">
              My Bookings
            </button>
          </Link>
        </div>

      </div>

    </Layout>
  );
}

export default Home;