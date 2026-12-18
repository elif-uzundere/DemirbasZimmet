import axios from "axios";

const API_URL = "http://localhost:5253/api"; // Kendi API portunla değiştir

const api = axios.create({
  baseURL: API_URL,
});

// Her isteğe otomatik JWT token ekle
api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export default api;