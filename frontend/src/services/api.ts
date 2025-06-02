import axios from 'axios';
const API_URL = 'http://localhost:5001/api';

export interface Hotel {
  id: number;
  name: string;
  checkInTime: string;
}

export interface ExtrasType {
  id: number;
  name: string;
  price: number;
  description: string;
}

export interface Room {
  id: number;
  name: string;
  capacity: number;
  roomType: {
    id: number;
    name: string;
    category: string;
  };
}

export interface FacilityType {
  id: number;
  name: string;
  description: string;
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

export const getHotelById = async (id: number): Promise<Hotel> => {
  const response = await axios.get<Hotel>(`${API_URL}/hotel/${id}`);
  return response.data;
};

export const getExtrasType = async (): Promise<ExtrasType[]> => {
  const response = await axios.get<ExtrasType[]>(`${API_URL}/extrastype`);
  return response.data;
};

export const getFacilityType = async (): Promise<FacilityType[]> => {
  const response = await axios.get<FacilityType[]>(`${API_URL}/facilitytype`);
  return response.data;
}

export async function login(username: string, password: string) {
  const response = await axios.post(`${API_URL}/auth/login`, { username, password });
  return response.data;
}