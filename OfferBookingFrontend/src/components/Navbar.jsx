import { Link, useNavigate } from "react-router-dom";

function Navbar() {

  const navigate = useNavigate();

  function logout() {
    localStorage.removeItem("token");
    navigate("/login");
  }

  return (
    <nav className="navbar">
      <div className="container nav-content">

        <div className="logo">
          Offer Booking
        </div>

        <div className="nav-links">
          <Link to="/">Home</Link>
          <Link to="/offers">Offers</Link>
          <Link to="/bookings">Bookings</Link>
          <Link to="/admin">Admin</Link>

          <button
            className="btn btn-danger"
            onClick={logout}
          >
            Logout
          </button>
        </div>

      </div>
    </nav>
  );
}

export default Navbar;