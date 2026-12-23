import { useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../api";

export default function DemirbasFormPage() {
  const [ad, setAd] = useState("");
  const [seriNo, setSeriNo] = useState("");
  const [kategori, setKategori] = useState("");
  const [durum, setDurum] = useState("Depoda");
  const [birimId, setBirimId] = useState(1);
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await api.post("/demirbaslar", {
        ad,
        seriNo,
        kategori,
        durum,
        birimId: Number(birimId),
      });
      navigate("/");
    } catch (err) {
      alert(err.response?.data?.mesaj || "Kayıt eklenirken hata oluştu.");
    }
  };

  return (
    <main style={{ maxWidth: 500, margin: "40px auto", padding: 16 }}>
      <h1>Yeni Demirbaş Ekle</h1>
      <form onSubmit={handleSubmit} style={{ display: "flex", flexDirection: "column", gap: 12 }}>
        <input
          placeholder="Demirbaş Adı"
          value={ad}
          onChange={(e) => setAd(e.target.value)}
          required
        />
        <input
          placeholder="Seri No"
          value={seriNo}
          onChange={(e) => setSeriNo(e.target.value)}
          required
        />
        <input
          placeholder="Kategori"
          value={kategori}
          onChange={(e) => setKategori(e.target.value)}
        />
        <select value={durum} onChange={(e) => setDurum(e.target.value)}>
  <option value="Depoda">Depoda</option>
  <option value="Arizali">Arızalı</option>
</select>
        <input
          type="number"
          min="1"
          placeholder="Birim ID (örn: 1)"
          value={birimId}
          onChange={(e) => setBirimId(e.target.value)}
          required
        />
        <button type="submit">Kaydet</button>
      </form>
    </main>
  );
}