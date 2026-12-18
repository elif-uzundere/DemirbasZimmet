import { useEffect, useState } from "react";
import { io } from "socket.io-client";

const SOCKET_URL = "http://localhost:4000";

export default function LiveNotifications() {
  const [notifications, setNotifications] = useState([]);

  useEffect(() => {
    const socket = io(SOCKET_URL);

    socket.on("yeni_bildirim", (data) => {
      setNotifications((prev) => [data, ...prev].slice(0, 5));

      // 5 saniye sonra bildirimi otomatik kaldır
      setTimeout(() => {
        setNotifications((prev) => prev.filter((n) => n.id !== data.id));
      }, 5000);
    });

    return () => socket.disconnect();
  }, []);

  if (notifications.length === 0) return null;

  return (
    <div style={{ position: "fixed", top: 16, right: 16, zIndex: 9999, display: "flex", flexDirection: "column", gap: 8 }}>
      {notifications.map((n) => (
        <div
          key={n.id}
          style={{
            background: n.tip === "success" ? "#16a34a" : n.tip === "warning" ? "#d97706" : "#2563eb",
            color: "#fff",
            padding: "12px 16px",
            borderRadius: 8,
            boxShadow: "0 4px 12px rgba(0,0,0,0.2)",
            minWidth: 260,
          }}
        >
          <strong>{n.baslik}</strong>
          <div style={{ fontSize: 13, marginTop: 4 }}>{n.mesaj}</div>
        </div>
      ))}
    </div>
  );
}