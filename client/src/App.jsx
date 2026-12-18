import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import LiveNotifications from "./components/LiveNotifications";
import LoginPage from "./pages/LoginPage";
import DemirbasListPage from "./pages/DemirbasListPage";
import DemirbasFormPage from "./pages/DemirbasFormPage";
import DemirbasDetailPage from "./pages/DemirbasDetailPage";

function ProtectedRoute({ children }) {
  const token = localStorage.getItem("token");
  return token ? children : <Navigate to="/login" />;
}

export default function App() {
  return (
    <BrowserRouter>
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
      </Routes>
    </BrowserRouter>
  );
}