import Layout from "../components/Layout";

function AddOffer() {
  return (
    <Layout>

      <div className="form-box">

        <h1
          style={{
            textAlign: "center",
            marginBottom: "20px",
          }}
        >
          Add Offer
        </h1>

        <input
          type="text"
          placeholder="Offer Title"
          className="input"
        />

        <textarea
          placeholder="Description"
          className="input"
          rows="4"
        />

        <input
          type="number"
          placeholder="Discount"
          className="input"
        />

        <button
          className="btn btn-success"
          style={{ width: "100%" }}
        >
          Add Offer
        </button>

      </div>

    </Layout>
  );
}

export default AddOffer;