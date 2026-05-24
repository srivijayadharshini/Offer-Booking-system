import Layout from "../components/Layout";

function Bookings() {
  return (
    <Layout>

      <h1 className="title">My Bookings</h1>

      <div className="card">
        <h2>Summer Sale Booking</h2>

        <p style={{ marginTop: "10px" }}>
          Status: Confirmed
        </p>
      </div>

    </Layout>
  );
}

export default Bookings;