import { useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../api";

export default function DemirbasFormPage() {
  const [ad, setAd] = useState("");
  const [seriNo, setSeriNo] = useState("");
  const [kategori, setKategori] = useState("");
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await api.post("/demirbaslar", { ad, seriNo, kategori });
      navigate("/");
    } catch {
      alert("Kayıt eklenirken hata oluştu.");
    }
  };

  return (
    <main style={{ maxWidth: 500, margin: "24px auto", padding: 16 }}>
      <h1>Yeni Demirbaş Ekle</h1>
      <form onSubmit={handleSubmit} style={{ display: "flex", flexDirection: "column", gap: 12 }}>
        <input placeholder="Demirbaş Adı" value={ad} onChange={(e) => setAd(e.target.value)} required />
        <input placeholder="Seri No" value={seriNo} onChange={(e) => setSeriNo(e.target.value)} required />
        <input placeholder="Kategori" value={kategori} onChange={(e) => setKategori(e.target.value)} />
        <button type="submit">Kaydet</button>
      </form>
    </main>
  );
}