import axios from 'axios';
const API_URL = '/api';

export interface Hotel {
  id: number;
  name: string;
  checkInTime: string;
}

axios.interceptors.request.use((config) => {
  const token = localStorage.getItem("jwt");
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