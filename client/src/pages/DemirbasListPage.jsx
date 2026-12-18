import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import api from "../api";

export default function DemirbasListPage() {
  const [items, setItems] = useState([]);
  const [arama, setArama] = useState("");
  const [durum, setDurum] = useState("");
  const [sayfa, setSayfa] = useState(1);

  const loadData = async () => {
    try {
      const res = await api.get("/demirbaslar", {
        params: { arama, durum, sayfa, sayfaBoyutu: 10 },
      });
      setItems(Array.isArray(res.data) ? res.data : res.data.veriler || []);
    } catch (err) {
      console.error("Liste alınamadı:", err);
    }
  };

  useEffect(() => {
    loadData();
  }, [sayfa]);

  const handleFilter = (e) => {
    e.preventDefault();
    setSayfa(1);
    loadData();
  };

  return (
    <main style={{ maxWidth: 960, margin: "24px auto", padding: 16 }}>
      <header style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
        <h1>Demirbaş Listesi</h1>
        <Link to="/ekle">+ Yeni Demirbaş</Link>
      </header>

      <form onSubmit={handleFilter} style={{ display: "flex", gap: 8, margin: "16px 0" }}>
        <input
          type="text"
          placeholder="Demirbaş adı veya seri no..."
          value={arama}
          onChange={(e) => setArama(e.target.value)}
        />
        <select value={durum} onChange={(e) => setDurum(e.target.value)}>
          <option value="">Tüm Durumlar</option>
          <option value="Depoda">Depoda</option>
          <option value="Zimmetli">Zimmetli</option>
          <option value="Bakimda">Bakımda</option>
        </select>
        <button type="submit">Filtrele</button>
      </form>

      <table width="100%" border="1" cellPadding="8" style={{ borderCollapse: "collapse" }}>
        <thead>
          <tr>
            <th>ID</th>
            <th>Ad</th>
            <th>Durum</th>
            <th>İşlemler</th>
          </tr>
        </thead>
        <tbody>
          {items.length === 0 ? (
            <tr><td colSpan="4">Kayıt bulunamadı.</td></tr>
          ) : (
            items.map((item) => (
              <tr key={item.id}>
                <td>{item.id}</td>
                <td>{item.ad}</td>
                <td>{item.durum}</td>
                <td>
                  <Link to={`/demirbas/${item.id}`}>Detay / Zimmet</Link>
                </td>
              </tr>
            ))
          )}
        </tbody>
      </table>

      <div style={{ marginTop: 16, display: "flex", gap: 8, alignItems: "center" }}>
        <button disabled={sayfa === 1} onClick={() => setSayfa((s) => s - 1)}>Önceki</button>
        <span>Sayfa {sayfa}</span>
        <button onClick={() => setSayfa((s) => s + 1)}>Sonraki</button>
      </div>
    </main>
  );
}