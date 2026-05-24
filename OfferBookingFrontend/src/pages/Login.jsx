import { useNavigate, Link } from "react-router-dom";

function Login() {

  const navigate = useNavigate();

  function handleLogin(e) {
    e.preventDefault();

    localStorage.setItem("token", "demo");

    navigate("/");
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
          Login
        </h1>

        <form onSubmit={handleLogin}>

          <input
            type="email"
            placeholder="Email"
            className="input"
          />

          <input
            type="password"
            placeholder="Password"
            className="input"
          />

          <button
            className="btn btn-primary"
            style={{ width: "100%" }}
          >
            Login
          </button>

        </form>

        <p
          style={{
            marginTop: "20px",
            textAlign: "center",
          }}
        >
          Don't have an account?
          <Link to="/register"> Register</Link>
        </p>

      </div>

    </div>
  );
}

export default Login;