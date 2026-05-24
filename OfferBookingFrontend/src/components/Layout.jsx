import Navbar from "./Navbar";

function Layout({ children }) {
  return (
    <>
      <Navbar />

      <div className="container page">
        {children}
      </div>
    </>
  );
}

export default Layout;