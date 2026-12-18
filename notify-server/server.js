const express = require("express");
const http = require("http");
const { Server } = require("socket.io");
const cors = require("cors");

const app = express();
app.use(cors());
app.use(express.json());

const server = http.createServer(app);
const io = new Server(server, {
  cors: {
    origin: "*", // React geliştirme sunucusundan (localhost:5173) bağlantıya izin ver
    methods: ["GET", "POST"],
  },
});

io.on("connection", (socket) => {
  console.log("Yeni istemci bağlandı:", socket.id);

  socket.on("disconnect", () => {
    console.log("İstemci ayrıldı:", socket.id);
  });
});

// ASP.NET Core API'nin bildirim tetikleyeceği uç nokta
app.post("/notify", (req, res) => {
  const { baslik, mesaj, tip, tarih } = req.body;

  const bildirim = {
    id: Date.now(),
    baslik: baslik || "Sistem Bildirimi",
    mesaj: mesaj || "",
    tip: tip || "info",
    tarih: tarih || new Date().toISOString(),
  };

  io.emit("yeni_bildirim", bildirim);
  console.log("Bildirim yayınlandı:", bildirim.mesaj);

  res.status(200).json({ durum: "ok", bildirim });
});

const PORT = 4000;
server.listen(PORT, () => {
  console.log(`Socket.io bildirim servisi http://localhost:${PORT} adresinde çalışıyor.`);
});