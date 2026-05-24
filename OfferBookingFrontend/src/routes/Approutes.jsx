import { Routes, Route, Navigate } from "react-router-dom";

import Home from "../pages/Home";
import Login from "../pages/Login";
import Register from "../pages/Register";
import Offers from "../pages/Offers";
import Bookings from "../pages/Bookings";
import AddOffer from "../pages/AddOffer";
import AdminDashboard from "../pages/AdminDashboard";

function AppRoutes() {

  const token = localStorage.getItem("token");

  return (
    <Routes>

      <Route
        path="/login"
        element={<Login />}
      />

      <Route
        path="/register"
        element={<Register />}
      />

      <Route
        path="/"
        element={
          token
            ? <Home />
            : <Navigate to="/login" />
        }
      />

      <Route
        path="/offers"
        element={
          token
            ? <Offers />
            : <Navigate to="/login" />
        }
      />

      <Route
        path="/bookings"
        element={
          token
            ? <Bookings />
            : <Navigate to="/login" />
        }
      />

      <Route
        path="/add-offer"
        element={
          token
            ? <AddOffer />
            : <Navigate to="/login" />
        }
      />

      <Route
        path="/admin"
        element={
          token
            ? <AdminDashboard />
            : <Navigate to="/login" />
        }
      />

    </Routes>
  );
}

export default AppRoutes;