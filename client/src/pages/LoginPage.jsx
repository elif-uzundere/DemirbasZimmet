import { useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../api";

export default function LoginPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");
    try {
      const res = await api.post("/auth/login", { email, sifre: password });
      localStorage.setItem("token", res.data.token);
      navigate("/");
    } catch {
      setError("E-posta veya şifre hatalı.");
    }
  };

  return (
    <main
      style={{
        maxWidth: 400,
        margin: "80px auto",
        padding: 24,
        border: "1px solid #111",
        borderRadius: 4,
      }}
    >
      <h1 style={{ fontSize: 26, lineHeight: 1.2, marginBottom: 8 }}>
        Demirbaş Zimmet Takibi
      </h1>
      <p style={{ marginTop: 0, marginBottom: 16 }}>Sisteme giriş yapın</p>
      {error && <p style={{ color: "red", marginBottom: 12 }}>{error}</p>}
      <form
        onSubmit={handleSubmit}
        style={{ display: "flex", flexDirection: "column", gap: 12 }}
      >
        <input
          type="email"
          placeholder="E-posta"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
        />
        <input
          type="password"
          placeholder="Şifre"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
        />
        <button type="submit">Giriş Yap</button>
      </form>
    </main>
  );
}