import { useState, useEffect } from "react";
import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import LoginPage from "./pages/LoginPage";
import DemirbasListPage from "./pages/DemirbasListPage";
import DemirbasFormPage from "./pages/DemirbasFormPage";
import DemirbasDetailPage from "./pages/DemirbasDetailPage";
import LiveNotifications from "./components/LiveNotifications";

function ProtectedRoute({ children }) {
  const token = localStorage.getItem("token");
  return token ? children : <Navigate to="/login" replace />;
}

export default function App() {
  const [dark, setDark] = useState(
    () => localStorage.getItem("theme") === "dark"
  );

  useEffect(() => {
    document.body.classList.toggle("dark", dark);
    localStorage.setItem("theme", dark ? "dark" : "light");
  }, [dark]);

  return (
    <BrowserRouter>
      <button
        className="theme-toggle"
        onClick={() => setDark((prev) => !prev)}
      >
        {dark ? "☀️ Aydınlık Mod" : "🌙 Karanlık Mod"}
      </button>

      <LiveNotifications />

      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route
          path="/"
          element={
            <ProtectedRoute>
              <DemirbasListPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/ekle"
          element={
            <ProtectedRoute>
              <DemirbasFormPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/demirbas/:id"
          element={
            <ProtectedRoute>
              <DemirbasDetailPage />
            </ProtectedRoute>
          }
        />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}