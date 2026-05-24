import Layout from "../components/Layout";

function AdminDashboard() {

  return (
    <Layout>

      <h1 className="title">
        Admin Dashboard
      </h1>

      <div className="grid">

        <div className="card">
          <h2>Total Users</h2>
          <h1>120</h1>
        </div>

        <div className="card">
          <h2>Total Offers</h2>
          <h1>45</h1>
        </div>

        <div className="card">
          <h2>Total Bookings</h2>
          <h1>350</h1>
        </div>

      </div>

    </Layout>
  );
}

export default AdminDashboard;