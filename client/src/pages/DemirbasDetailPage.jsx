import { useEffect, useState } from "react";
import { useParams, Link } from "react-router-dom";
import api from "../api";

export default function DemirbasDetailPage() {
  const { id } = useParams();
  const [item, setItem] = useState(null);

  useEffect(() => {
    api.get(`/demirbaslar/${id}`)
      .then((res) => setItem(res.data.demirbas))
      .catch(console.error);
  }, [id]);

  if (!item) return <p style={{ padding: 24 }}>Yükleniyor...</p>;

  return (
    <main style={{ maxWidth: 600, margin: "24px auto", padding: 16 }}>
      <h1>{item.ad}</h1>
      <p><strong>ID:</strong> {item.id}</p>
      <p><strong>Seri No:</strong> {item.seriNo}</p>
      <p><strong>Kategori:</strong> {item.kategori}</p>
      <p><strong>Birim:</strong> {item.birimAd}</p>
      <p><strong>Durum:</strong> {item.durum}</p>
      <Link to="/">← Listeye Dön</Link>
    </main>
  );
}