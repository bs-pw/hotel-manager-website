import axios from 'axios';
const API_URL = 'http://localhost:5001/api';

export interface Hotel {
  id: number;
  name: string;
  checkInTime: string;
}

axios.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) {
    config.headers = config.headers || {};
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export const getHotels = async (): Promise<Hotel[]> => {
  const response = await axios.get<Hotel[]>(`${API_URL}/hotel`);
  return response.data;
};

export async function login(username: string, password: string) {
  const response = await axios.post(`${API_URL}/auth/login`, { username, password });
  return response.data;
}