import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import axios from "axios";

function Register() {

  const navigate = useNavigate();

  const [formData, setFormData] = useState({
    name: "",
    email: "",
    password: "",
  });

  const [loading, setLoading] = useState(false);

  const [message, setMessage] = useState("");

  function handleChange(e) {

    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  }

  async function handleRegister(e) {

    e.preventDefault();

    setMessage("");

    if (
      !formData.name ||
      !formData.email ||
      !formData.password
    ) {
      setMessage("Please fill all fields");
      return;
    }

    try {

      setLoading(true);

      // CHANGE THIS URL TO YOUR BACKEND API
      await axios.post(
        "http://localhost:5000/api/auth/register",
        formData
      );

      setMessage("Registration successful");

      setTimeout(() => {
        navigate("/login");
      }, 1500);

    } catch (error) {

      console.log(error);

      setMessage(
        error.response?.data?.message ||
        "Registration failed"
      );

    } finally {

      setLoading(false);
    }
  }

  return (

    <div className="page">

      <div className="form-box">

        <h1
          style={{
            textAlign: "center",
            marginBottom: "25px",
          }}
        >
          Create Account
        </h1>

        <form onSubmit={handleRegister}>

          <input
            type="text"
            name="name"
            placeholder="Enter Name"
            className="input"
            value={formData.name}
            onChange={handleChange}
          />

          <input
            type="email"
            name="email"
            placeholder="Enter Email"
            className="input"
            value={formData.email}
            onChange={handleChange}
          />

          <input
            type="password"
            name="password"
            placeholder="Enter Password"
            className="input"
            value={formData.password}
            onChange={handleChange}
          />

          <button
            className="btn btn-success"
            style={{ width: "100%" }}
            disabled={loading}
          >
            {
              loading
                ? "Creating Account..."
                : "Create Account"
            }
          </button>

        </form>

        {
          message && (
            <p
              style={{
                marginTop: "15px",
                textAlign: "center",
                color:
                  message.includes("successful")
                    ? "green"
                    : "red",
              }}
            >
              {message}
            </p>
          )
        }

        <p
          style={{
            marginTop: "20px",
            textAlign: "center",
          }}
        >
          Already have an account?
          <Link to="/login"> Login</Link>
        </p>

      </div>

    </div>
  );
}

export default Register;